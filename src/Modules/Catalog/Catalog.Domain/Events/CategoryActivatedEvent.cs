// -----------------------------------------------------------------------------------
// Filename: CategoryActivatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a category is activated.
/// </summary>
public record CategoryActivatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryActivatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryActivatedEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the category that was activated.
    /// </summary>
    public Category Item { get; }
}
