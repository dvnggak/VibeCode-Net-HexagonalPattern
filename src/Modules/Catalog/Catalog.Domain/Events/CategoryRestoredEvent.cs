// -----------------------------------------------------------------------------------
// Filename: CategoryRestoredEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a category is restored.
/// </summary>
public record CategoryRestoredEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryRestoredEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryRestoredEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the restored category.
    /// </summary>
    public Category Item { get; }
}
