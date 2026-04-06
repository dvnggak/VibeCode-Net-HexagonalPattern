// -----------------------------------------------------------------------------------
// Filename: CategoryCreatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a new category is created.
/// </summary>
public record CategoryCreatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryCreatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public CategoryCreatedEvent(Category item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the category that was created.
    /// </summary>
    public Category Item { get; }
}
