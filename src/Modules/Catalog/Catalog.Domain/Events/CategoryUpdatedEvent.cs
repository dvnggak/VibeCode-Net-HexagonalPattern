// -----------------------------------------------------------------------------------
// Filename: CategoryUpdatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a category is updated.
/// </summary>
public record CategoryUpdatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryUpdatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryUpdatedEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the category that was updated.
    /// </summary>
    public Category Item { get; }
}
