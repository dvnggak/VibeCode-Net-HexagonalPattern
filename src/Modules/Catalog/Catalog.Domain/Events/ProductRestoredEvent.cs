// -----------------------------------------------------------------------------------
// Filename: ProductRestoredEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a product is restored.
/// </summary>
public record ProductRestoredEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductRestoredEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductRestoredEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was restored.
    /// </summary>
    public Product Item { get; }
}
