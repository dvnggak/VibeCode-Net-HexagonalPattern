// -----------------------------------------------------------------------------------
// Filename: CategoryMapper.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.Common.Mappers;

/// <summary>
/// Mapper for Category entity to DTO conversions.
/// </summary>
/// <remarks>
/// Entity creation and updates are now handled by entity factory methods and behavior methods
/// (Category.Create, UpdateName, UpdateDescription, etc.) following rich domain model principles.
/// </remarks>
[Mapper]
public sealed partial class CategoryMapper
{
    /// <summary>
    /// Maps a category entity to its DTO representation.
    /// </summary>
    /// <param name="category">The category entity to map.</param>
    /// <returns>The mapped <see cref="CategoryDto"/>.</returns>
    [MapperIgnoreSource(nameof(Category.Products))]
    [MapperIgnoreSource(nameof(Category.CreatedBy))]
    [MapperIgnoreSource(nameof(Category.CreatedAt))]
    [MapperIgnoreSource(nameof(Category.UpdatedBy))]
    [MapperIgnoreSource(nameof(Category.UpdatedAt))]
    [MapperIgnoreSource(nameof(Category.DeletedBy))]
    [MapperIgnoreSource(nameof(Category.DomainEvents))]
    public partial CategoryDto ToDto(Category category);

    /// <summary>
    /// Maps a paged result of categories to DTOs.
    /// </summary>
    /// <param name="source">The paged result of entities.</param>
    /// <returns>Paged result of DTOs.</returns>
    public partial PagedResult<CategoryDto> ToDto(PagedResult<Category> source);
}
