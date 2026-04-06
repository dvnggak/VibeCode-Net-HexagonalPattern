// -----------------------------------------------------------------------------------
// Filename: ProductMapper.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.Common.Mappers;

/// <summary>
/// Mapper for Product entity to DTO conversions.
/// </summary>
/// <remarks>
/// Entity creation and updates are now handled by entity factory methods and behavior methods
/// (Product.Create, UpdateName, UpdatePrice, etc.) following rich domain model principles.
/// </remarks>
[Mapper]
public sealed partial class ProductMapper
{
    /// <summary>
    /// Maps a product entity to its DTO representation.
    /// </summary>
    /// <param name="product">The product entity to map.</param>
    /// <returns>The mapped <see cref="ProductDto"/>.</returns>
    [MapperIgnoreSource(nameof(Product.CreatedBy))]
    [MapperIgnoreSource(nameof(Product.CreatedAt))]
    [MapperIgnoreSource(nameof(Product.UpdatedBy))]
    [MapperIgnoreSource(nameof(Product.UpdatedAt))]
    [MapperIgnoreSource(nameof(Product.DeletedBy))]
    [MapperIgnoreSource(nameof(Product.DomainEvents))]
    [MapperIgnoreSource(nameof(Product.Category))]
    public partial ProductDto ToDto(Product product);

    /// <summary>
    /// Maps a paged result of products to DTOs.
    /// </summary>
    /// <param name="source">The paged result of entities.</param>
    /// <returns>Paged result of DTOs.</returns>
    public partial PagedResult<ProductDto> ToDto(PagedResult<Product> source);
}
