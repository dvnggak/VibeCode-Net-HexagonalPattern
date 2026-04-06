// -----------------------------------------------------------------------------------
// Filename: IDomainEvent.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Common;

/// <summary>
/// Marker interface for domain events, independent from transport/framework.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets occurrence timestamp of the event in UTC.
    /// </summary>
    DateTimeOffset OccurredOn { get; }
}
