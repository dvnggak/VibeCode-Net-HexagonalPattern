// -----------------------------------------------------------------------------------
// Filename: ProductDeletedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a product is deleted.
/// </summary>
public record ProductDeletedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDeletedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductDeletedEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was deleted.
    /// </summary>
    public Product Item { get; }
}
