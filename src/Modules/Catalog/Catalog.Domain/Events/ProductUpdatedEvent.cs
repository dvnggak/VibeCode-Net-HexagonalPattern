// -----------------------------------------------------------------------------------
// Filename: ProductUpdatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a product is updated.
/// </summary>
public record ProductUpdatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductUpdatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductUpdatedEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was updated.
    /// </summary>
    public Product Item { get; }
}
