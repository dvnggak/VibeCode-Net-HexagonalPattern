// -----------------------------------------------------------------------------------
// Filename: IEventHandler.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Eventing;

/// <summary>
/// Generic event handler interface for domain events.
/// </summary>
/// <typeparam name="TEvent">Domain event type.</typeparam>
public interface IEventHandler<in TEvent>
{
    /// <summary>
    /// Handle event asynchronously.
    /// </summary>
    /// <param name="evt">The event instance.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task HandleAsync(TEvent evt, CancellationToken cancellationToken);
}
