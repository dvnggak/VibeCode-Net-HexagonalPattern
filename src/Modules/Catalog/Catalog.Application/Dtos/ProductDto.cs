// -----------------------------------------------------------------------------------
// Filename: ProductDto.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.Dtos;

/// <summary>
/// DTO for Product.
/// </summary>
public sealed record ProductDto
{
    /// <summary>
    /// Gets product Identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets product Name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets product Description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets product Price.
    /// </summary>
    public decimal Price { get; init; }

    /// <summary>
    /// Gets product Category Identifier.
    /// </summary>
    public Guid CategoryId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the product is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets the date and time when the product was deleted.
    /// </summary>
    public DateTimeOffset? DeletedAt { get; init; }
}
