// -----------------------------------------------------------------------------------
// Filename: MessagingBackgroundService.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Interfaces;

namespace NetCa.Web.Services;

/// <summary>
/// Background service for managing messaging subscriptions.
/// </summary>
public sealed class MessagingBackgroundService : BackgroundService
{
    private readonly IMessageSubscriber _subscriber;
    private readonly AppSetting _appSetting;
    private readonly ILogger<MessagingBackgroundService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MessagingBackgroundService"/> class.
    /// </summary>
    /// <param name="subscriber">The message subscriber.</param>
    /// <param name="appSetting">The application settings.</param>
    /// <param name="logger">The logger.</param>
    public MessagingBackgroundService(
        IMessageSubscriber subscriber,
        AppSetting appSetting,
        ILogger<MessagingBackgroundService> logger)
    {
        _subscriber = subscriber;
        _appSetting = appSetting;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_appSetting.MessagingSettings.IsEnabled)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Messaging is disabled. Background service will not start subscriptions");
            }

            return;
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Starting MessagingBackgroundService...");
        }

        try
        {
            foreach (var connectionName in _appSetting.MessagingSettings.Connections.Select(connectionEntry => connectionEntry.Key))
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Subscribing to connection: {ConnectionName}", connectionName);
                }

                try
                {
                    // Using object as payload type for general logging/testing
                    await _subscriber.SubscribeAsync<object>(
                        connectionName,
                        (cloudEvent, _) =>
                        {
                            if (_logger.IsEnabled(LogLevel.Information))
                            {
                                _logger.LogInformation(
                                    "RECEIVED EVENT -> Connection: {ConnectionName}, Id: {EventId}, Type: {EventType}, Source: {Source}, Data: {Data}",
                                    connectionName,
                                    cloudEvent.Id,
                                    cloudEvent.Type,
                                    cloudEvent.Source,
                                    cloudEvent.Data);
                            }

                            return Task.CompletedTask;
                        },
                        stoppingToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    if (_logger.IsEnabled(LogLevel.Error))
                    {
                        _logger.LogError(ex, "Failed to subscribe to connection: {ConnectionName}", connectionName);
                    }
                }
            }

            // Keep the service alive while stoppingToken is not cancelled
            await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("MessagingBackgroundService is stopping");
            }
        }
        catch (Exception ex)
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(ex, "Error in MessagingBackgroundService execution");
            }
        }
    }
}
