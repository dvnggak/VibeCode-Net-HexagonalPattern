// -----------------------------------------------------------------------------------
// Filename: DomainEventPublisher.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Eventing;

/// <summary>
/// Domain event publisher that resolves event handlers from DI and invokes them sequentially.
/// </summary>
public sealed class DomainEventPublisher : IEventPublisher
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainEventPublisher"/> class.
    /// </summary>
    /// <param name="serviceProvider"></param>
    public DomainEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Publishes a single event to registered handlers asynchronously.
    /// </summary>
    /// <param name="evt"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task PublishAsync(BaseEvent evt, CancellationToken cancellationToken)
    {
        var eventType = evt.GetType();
        var handlerGeneric = typeof(IEventHandler<>).MakeGenericType(eventType);
        var enumerableHandlerType = typeof(IEnumerable<>).MakeGenericType(handlerGeneric);
        var handlers = _serviceProvider.GetService(enumerableHandlerType) as IEnumerable<object> ?? Array.Empty<object>();

        foreach (var handler in handlers)
        {
            var method = handlerGeneric.GetMethod("HandleAsync");

            var task = (Task?)method?.Invoke(handler, [evt, cancellationToken]);
            if (task != null)
            {
                await task.ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Publishes multiple events to registered handlers asynchronously.
    /// </summary>
    /// <param name="events"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task PublishAsync(IEnumerable<BaseEvent> events, CancellationToken cancellationToken)
    {
        foreach (var evt in events)
        {
            await PublishAsync(evt, cancellationToken).ConfigureAwait(false);
        }
    }
}
