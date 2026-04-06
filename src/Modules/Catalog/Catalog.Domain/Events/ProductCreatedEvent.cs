// -----------------------------------------------------------------------------------
// Filename: ProductCreatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a new category is created.
/// </summary>
public record ProductCreatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductCreatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductCreatedEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was created.
    /// </summary>
    public Product Item { get; }
}
