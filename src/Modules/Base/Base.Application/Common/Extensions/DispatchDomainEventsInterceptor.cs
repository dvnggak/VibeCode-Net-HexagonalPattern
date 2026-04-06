// -----------------------------------------------------------------------------------
// Filename: DispatchDomainEventsInterceptor.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NetCa.Modules.Base.Application.Common.Eventing;

namespace NetCa.Modules.Base.Application.Common.Extensions;

/// <summary>
/// Interceptor for dispatching domain events after database save changes.
/// </summary>
public sealed class DispatchDomainEventsInterceptor : SaveChangesInterceptor
{
    private readonly IEventPublisher _publisher;

    /// <summary>
    /// Initializes a new instance of the <see cref="DispatchDomainEventsInterceptor"/> class.
    /// Constructor for DispatchDomainEventsInterceptor.
    /// </summary>
    /// <param name="publisher">Event publisher instance.</param>
    public DispatchDomainEventsInterceptor(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

    /// <summary>
    /// Overrides the base method to dispatch domain events after synchronous save changes.
    /// </summary>
    /// <param name="eventData">Event data containing the DbContext.</param>
    /// <param name="result">The result of the save operation.</param>
    /// <returns></returns>
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        PublishEventsAsync(eventData.Context, CancellationToken.None).GetAwaiter().GetResult();
        return base.SavedChanges(eventData, result);
    }

    /// <summary>
    /// Overrides the base method to dispatch domain events after asynchronous save changes.
    /// </summary>
    /// <param name="eventData">Event data containing the DbContext.</param>
    /// <param name="result">The result of the save operation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default
    )
    {
        await PublishEventsAsync(eventData.Context, cancellationToken).ConfigureAwait(false);
        return await base.SavedChangesAsync(eventData, result, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Publishes domain events asynchronously.
    /// </summary>
    /// <param name="context">The DbContext instance.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task PublishEventsAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null)
        {
            return;
        }

        // Collect and clear domain events from tracked entities
        var events = new List<BaseEvent>();
        foreach (
            var (entry, domainEvents) in from entry in context
                .ChangeTracker
                .Entries<BaseEntity<Guid>>()
                                         let domainEvents = entry.Entity.DomainEvents.ToList()
                                         select (entry, domainEvents)
        )
        {
            entry.Entity.ClearDomainEvents();
            events.AddRange(domainEvents);
        }

        if (events.Count == 0)
        {
            return;
        }

        await _publisher.PublishAsync(events, cancellationToken).ConfigureAwait(false);
    }
}
