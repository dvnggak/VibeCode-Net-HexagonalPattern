// -----------------------------------------------------------------------------------
// Filename: IMessageSubscriber.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Modules.Base.Application.Common.Interfaces;

/// <summary>
/// Interface for subscribing to messages from the message bus.
/// </summary>
public interface IMessageSubscriber
{
    /// <summary>
    /// Subscribes to messages from a specific named connection.
    /// </summary>
    /// <typeparam name="T">The type of the message payload.</typeparam>
    /// <param name="connectionName">The name of the connection to subscribe to.</param>
    /// <param name="handler">The handler to process incoming messages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task SubscribeAsync<T>(
        string connectionName,
        Func<CloudEvent<T>, CancellationToken, Task> handler,
        CancellationToken cancellationToken = default)
        where T : class;
}
