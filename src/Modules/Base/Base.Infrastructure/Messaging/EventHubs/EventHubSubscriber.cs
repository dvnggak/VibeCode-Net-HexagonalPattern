// -----------------------------------------------------------------------------------
// Filename: EventHubSubscriber.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.EventHubs;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Infrastructure.Messaging.EventHubs;

/// <summary>
/// Adapter for subscribing to messages from Azure Event Hubs.
/// </summary>
public sealed class EventHubSubscriber : IMessageSubscriber, IAsyncDisposable
{
    private readonly MessagingSettings _settings;
    private readonly ILogger<EventHubSubscriber> _logger;
    private readonly ConcurrentDictionary<string, EventProcessorClient> _processors = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="EventHubSubscriber"/> class.
    /// </summary>
    /// <param name="settings">The messaging settings.</param>
    /// <param name="logger">The logger.</param>
    public EventHubSubscriber(MessagingSettings settings, ILogger<EventHubSubscriber> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task SubscribeAsync<T>(
        string connectionName,
        Func<CloudEvent<T>, CancellationToken, Task> handler,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var name = string.IsNullOrEmpty(connectionName) ? "Default" : connectionName;

        if (!_settings.Connections.TryGetValue(name, out var connection))
        {
            if (name == "Default" && _settings.Connections.Any())
            {
                connection = _settings.Connections.Values.First();
            }
            else
            {
                throw new ArgumentException($"Messaging connection '{name}' not found in configuration.");
            }
        }

        if (_processors.ContainsKey(name))
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Processor for connection '{ConnectionName}' is already subscribed", name);
            }

            return;
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Setting up EventHubSubscriber for {ConnectionName} (Hub: {EventHubName}, Group: {ConsumerGroup})", name, connection.EventHubName, connection.ConsumerGroup);
        }

        BlobContainerClient? storageClient = null;
        if (!string.IsNullOrEmpty(connection.StorageConnectionString) && !string.IsNullOrEmpty(connection.BlobContainerName))
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Using Blob Storage for checkpointing (Container: {ContainerName})", connection.BlobContainerName);
            }

            storageClient = new BlobContainerClient(connection.StorageConnectionString, connection.BlobContainerName);
            await storageClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        EventProcessorClient processor;
        if (storageClient != null)
        {
            processor = new EventProcessorClient(storageClient, connection.ConsumerGroup, connection.ConnectionString, connection.EventHubName);
        }
        else
        {
            // Note: EventProcessorClient REQUIRES a CheckpointStore for production use.
            // Using an in-memory store or throwing if not configured.
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Storage configuration missing for Event Hub connection '{ConnectionName}'. EventProcessorClient requires a checkpoint store", name);
            }

            throw new InvalidOperationException($"Storage configuration missing for Event Hub connection '{name}'. Subscription requires checkpointing storage.");
        }

        processor.ProcessEventAsync += async (processEventArgs) =>
        {
            try
            {
                if (processEventArgs.HasEvent)
                {
                    var body = processEventArgs.Data.EventBody.ToString();
                    var cloudEvent = JsonSerializer.Deserialize<CloudEvent<T>>(body);
                    if (cloudEvent != null)
                    {
                        if (_logger.IsEnabled(LogLevel.Debug))
                        {
                            _logger.LogDebug("Received event {Id} from {ConnectionName}", cloudEvent.Id, name);
                        }

                        await handler(cloudEvent, processEventArgs.CancellationToken).ConfigureAwait(false);

                        // Update checkpoint
                        await processEventArgs.UpdateCheckpointAsync(processEventArgs.CancellationToken).ConfigureAwait(false);
                    }
                }
            }
            catch (Exception ex)
            {
                if (_logger.IsEnabled(LogLevel.Error))
                {
                    _logger.LogError(ex, "Error processing event from {ConnectionName}", name);
                }
            }
        };

        processor.ProcessErrorAsync += (processErrorEventArgs) =>
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(processErrorEventArgs.Exception, "Error in EventProcessorClient for {ConnectionName}: {Operation}", name, processErrorEventArgs.Operation);
            }

            return Task.CompletedTask;
        };

        _processors.TryAdd(name, processor);

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Starting EventProcessorClient for {ConnectionName}", name);
        }

        await processor.StartProcessingAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        foreach (var processor in _processors.Values)
        {
            try
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Stopping EventProcessorClient...");
                }

                await processor.StopProcessingAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                if (_logger.IsEnabled(LogLevel.Error))
                {
                    _logger.LogError(ex, "Error stopping processor during disposal");
                }
            }
        }

        _processors.Clear();
    }
}
