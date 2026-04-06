// -----------------------------------------------------------------------------------
// Filename: CategoryDeletedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a category is deleted.
/// </summary>
public record CategoryDeletedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryDeletedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryDeletedEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the category that was deleted.
    /// </summary>
    public Category Item { get; }
}
