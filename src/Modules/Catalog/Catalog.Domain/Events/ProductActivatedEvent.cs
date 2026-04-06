// -----------------------------------------------------------------------------------
// Filename: ProductActivatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a product is activated.
/// </summary>
public record ProductActivatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductActivatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductActivatedEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was activated.
    /// </summary>
    public Product Item { get; }
}
