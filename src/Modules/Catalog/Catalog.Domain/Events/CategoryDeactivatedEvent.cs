// -----------------------------------------------------------------------------------
// Filename: CategoryDeactivatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a category is deactivated.
/// </summary>
public record CategoryDeactivatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryDeactivatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryDeactivatedEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the category that was deactivated.
    /// </summary>
    public Category Item { get; }
}
