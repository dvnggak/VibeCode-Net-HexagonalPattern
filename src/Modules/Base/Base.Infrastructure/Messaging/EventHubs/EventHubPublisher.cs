// -----------------------------------------------------------------------------------
// Filename: EventHubPublisher.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using Microsoft.Extensions.Logging;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Infrastructure.Messaging.EventHubs;

/// <summary>
/// Adpater for publishing messages to Azure Event Hubs.
/// </summary>
public sealed class EventHubPublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly MessagingSettings _settings;
    private readonly ConcurrentDictionary<string, EventHubProducerClient> _clients = new();
    private readonly ILogger<EventHubPublisher> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventHubPublisher"/> class.
    /// </summary>
    /// <param name="settings">The messaging settings.</param>
    /// <param name="logger">The logger.</param>
    public EventHubPublisher(MessagingSettings settings, ILogger<EventHubPublisher> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    private EventHubProducerClient GetClient(string? connectionName)
    {
        var name = string.IsNullOrEmpty(connectionName) ? "Default" : connectionName;

        if (_settings.Connections.TryGetValue(name, out var connection))
        {
            return _clients.GetOrAdd(
                name,
                _ => new EventHubProducerClient(connection.ConnectionString, connection.EventHubName));
        }

        if (name == "Default" && _settings.Connections.Any())
        {
            // Fallback to the first connection if "Default" is requested but not explicitly defined
            connection = _settings.Connections.Values.First();
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Connection 'Default' not found. Falling back to the first available connection: {EventHubName}", connection.EventHubName);
            }
        }
        else
        {
            throw new ArgumentException($"Messaging connection '{name}' not found in configuration.");
        }

        return _clients.GetOrAdd(name, _ => new EventHubProducerClient(connection.ConnectionString, connection.EventHubName));
    }

    /// <inheritdoc />
    public async Task PublishAsync<T>(CloudEvent<T> message, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Publishing message {Id} to Event Hub (Connection: {ConnectionName})", message.Id, connectionName ?? "Default");
        }

        var client = GetClient(connectionName);
        using var eventBatch = await client.CreateBatchAsync(cancellationToken).ConfigureAwait(false);

        var json = JsonSerializer.Serialize(message);
        var eventData = new EventData(Encoding.UTF8.GetBytes(json));

        if (!eventBatch.TryAdd(eventData))
        {
            throw new InvalidOperationException($"Message {message.Id} is too large for the batch.");
        }

        await client.SendAsync(eventBatch, cancellationToken).ConfigureAwait(false);

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Successfully published message {Id}", message.Id);
        }
    }

    /// <inheritdoc />
    public async Task PublishBatchAsync<T>(IEnumerable<CloudEvent<T>> messages, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Publishing batch of messages to Event Hub (Connection: {ConnectionName})", connectionName ?? "Default");
        }

        var client = GetClient(connectionName);
        using var eventBatch = await client.CreateBatchAsync(cancellationToken).ConfigureAwait(false);

        foreach (var message in messages)
        {
            var json = JsonSerializer.Serialize(message);
            var eventData = new EventData(Encoding.UTF8.GetBytes(json));

            if (!eventBatch.TryAdd(eventData))
            {
                if (eventBatch.Count > 0)
                {
                    await client.SendAsync(eventBatch, cancellationToken).ConfigureAwait(false);
                    using var nextBatch = await client.CreateBatchAsync(cancellationToken).ConfigureAwait(false);
                    if (!nextBatch.TryAdd(eventData))
                    {
                        throw new InvalidOperationException($"Message {message.Id} is too large for a new batch.");
                    }
                }
                else
                {
                    throw new InvalidOperationException($"Message {message.Id} is too large for an empty batch.");
                }
            }
        }

        if (eventBatch.Count > 0)
        {
            await client.SendAsync(eventBatch, cancellationToken).ConfigureAwait(false);
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Successfully published message batch");
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        foreach (var client in _clients.Values)
        {
            await client.DisposeAsync().ConfigureAwait(false);
        }

        _clients.Clear();
    }
}
