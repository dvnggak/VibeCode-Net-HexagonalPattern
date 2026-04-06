// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Application.UseCases.Products.GetProducts;

/// <summary>
/// Query to retrieve a list of Products with paging, sorting, and filtering.
/// </summary>
/// <param name="Search">Global search keyword.</param>
/// <param name="Sorts">Sorting expression, e.g., "name,-price".</param>
/// <param name="PageNumber">Page number (default: 1).</param>
/// <param name="PageSize">Page size (default: 10).</param>
/// <param name="IncludeDeleted">Whether to include soft-deleted records.</param>
/// <param name="IsActive">Filter by active status (null = all).</param>
/// <param name="CategoryId">Filter by category identifier (null = all).</param>
public sealed record GetProductsQuery(
    string? Search,
    string? Sorts,
    int PageNumber = 1,
    int PageSize = 10,
    bool IncludeDeleted = false,
    bool? IsActive = null,
    Guid? CategoryId = null) : ICommand<PagedResult<ProductDto>>;
