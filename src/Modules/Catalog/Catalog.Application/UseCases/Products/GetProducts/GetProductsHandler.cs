// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.GetProducts;

/// <summary>
/// Handler for GetProductsQuery.
/// </summary>
public sealed class GetProductsHandler(
    IProductRepository repository,
    ProductMapper mapper)
    : ICommandHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    /// <summary>
    /// Executes the query to retrieve a paginated list of Products.
    /// </summary>
    /// <param name="query">The query parameters.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A paged result containing product DTOs.</returns>
    public async Task<PagedResult<ProductDto>> ExecuteAsync(GetProductsQuery query, CancellationToken ct)
    {
        var options = new QueryOptions
        {
            Search = query.Search,
            Sorts = query.Sorts,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            IncludeDeleted = query.IncludeDeleted,
            IsActive = query.IsActive
        };

        var result = await repository.GetListAsync(options, query.CategoryId, ct).ConfigureAwait(false);
        return mapper.ToDto(result);
    }
}
