// -----------------------------------------------------------------------------------
// Filename: ChangeLog.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.ChangesLog.Domain.Entities;

/// <summary>
/// Represents a log of changes to an entity.
/// </summary>
public record ChangeLog
{
    /// <summary>
    /// Gets or sets unique identifier for the entity.
    /// </summary>
    public required Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the entity table.
    /// </summary>
    public string TableName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the primary key of the entities.
    /// </summary>
    public string PrimaryKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of change (Added, Modified, Deleted).
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the old values (JSON).
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// Gets or sets the new values (JSON).
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// Gets or sets the affected columns (JSON).
    /// </summary>
    public string? AffectedColumns { get; set; }

    /// <summary>
    /// Gets or sets the user id who made the change.
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Gets or sets the timestamp of the change.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }
}
