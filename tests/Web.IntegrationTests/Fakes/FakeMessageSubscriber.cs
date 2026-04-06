// -----------------------------------------------------------------------------------
// Filename: FakeMessageSubscriber.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Collections.Concurrent;
using NetCa.Modules.Base.Application.Common.Interfaces;
using NetCa.Modules.Base.Application.Common.Models.Messaging;

namespace NetCa.Web.IntegrationTests.Fakes;

/// <summary>
/// Fake implementation of IMessageSubscriber for integration testing.
/// </summary>
public sealed class FakeMessageSubscriber : IMessageSubscriber
{
    private readonly ConcurrentDictionary<string, List<Delegate>> _handlers = new();

    /// <summary>
    /// Gets the dictionary of handlers for each connection.
    /// </summary>
    public IReadOnlyDictionary<string, List<Delegate>> Handlers => _handlers;

    /// <inheritdoc />
    public Task SubscribeAsync<T>(
        string connectionName,
        Func<CloudEvent<T>, CancellationToken, Task> handler,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var handlers = _handlers.GetOrAdd(connectionName, _ => new List<Delegate>());
        lock (handlers)
        {
            handlers.Add(handler);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Simulates receiving a message on a specific connection.
    /// </summary>
    /// <typeparam name="T">The type of the message payload.</typeparam>
    /// <param name="connectionName">The name of the connection.</param>
    /// <param name="cloudEvent">The cloud event to simulate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task SimulateMessageAsync<T>(
        string connectionName,
        CloudEvent<T> cloudEvent,
        CancellationToken cancellationToken = default)
        where T : class
    {
        if (_handlers.TryGetValue(connectionName, out var handlers))
        {
            List<Delegate> handlersToInvoke;
            lock (handlers)
            {
                handlersToInvoke = handlers.ToList();
            }

            foreach (var handlerDelegate in handlersToInvoke)
            {
                if (handlerDelegate is Func<CloudEvent<T>, CancellationToken, Task> typedHandler)
                {
                    await typedHandler(cloudEvent, cancellationToken).ConfigureAwait(false);
                }
            }
        }
    }
}
