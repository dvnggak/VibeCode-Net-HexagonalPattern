// -----------------------------------------------------------------------------------
// Filename: IMessagePublisher.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Application.Common.Interfaces;

/// <summary>
/// Port for publishing messages to external messaging systems (e.g., Event Hubs, Service Bus).
/// </summary>
public interface IMessagePublisher
{
    /// <summary>
    /// Publishes a single message to the message bus.
    /// </summary>
    /// <typeparam name="T">The type of the message payload.</typeparam>
    /// <param name="message">The CloudEvent message to publish.</param>
    /// <param name="connectionName">The name of the connection to use (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task PublishAsync<T>(CloudEvent<T> message, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// Publishes a batch of messages to the message bus.
    /// </summary>
    /// <typeparam name="T">The type of the message payload.</typeparam>
    /// <param name="messages">The collection of CloudEvent messages to publish.</param>
    /// <param name="connectionName">The name of the connection to use (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task PublishBatchAsync<T>(IEnumerable<CloudEvent<T>> messages, string? connectionName = null, CancellationToken cancellationToken = default)
        where T : class;
}
