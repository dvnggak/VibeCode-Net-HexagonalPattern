// -----------------------------------------------------------------------------------
// Filename: IEventPublisher.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Eventing;

/// <summary>
/// Publish event domain to handle by registered event handlers.
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// Publish single event domain.
    /// </summary>
    /// <param name="evt">Event domain instance.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Task.</returns>
    Task PublishAsync(BaseEvent evt, CancellationToken cancellationToken);

    /// <summary>
    /// Publish multiple events domain sequentially.
    /// </summary>
    /// <param name="events">Event domain instances.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Task.</returns>
    Task PublishAsync(IEnumerable<BaseEvent> events, CancellationToken cancellationToken);
}
