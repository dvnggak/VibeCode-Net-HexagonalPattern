// -----------------------------------------------------------------------------------
// Filename: ProductDeactivatedEvent.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Events;

/// <summary>
/// Event triggered when a product is deactivated.
/// </summary>
public record ProductDeactivatedEvent : BaseEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDeactivatedEvent"/> class.
    /// </summary>
    /// <param name="item"></param>
    public ProductDeactivatedEvent(Product item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the product that was deactivated.
    /// </summary>
    public Product Item { get; }
}
