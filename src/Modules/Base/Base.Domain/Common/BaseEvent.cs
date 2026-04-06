// -----------------------------------------------------------------------------------
// Filename: BaseEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Common;

/// <summary>
/// Base class for domain events.
/// </summary>
public abstract record BaseEvent : IDomainEvent
{
    /// <summary>
    /// Gets occurrence timestamp of the event in UTC.
    /// </summary>
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
