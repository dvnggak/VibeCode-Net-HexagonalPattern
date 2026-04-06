// -----------------------------------------------------------------------------------
// Filename: GetCategoriesHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategories;

/// <summary>
/// Handler for GetCategoriesQuery.
/// </summary>
public sealed class GetCategoriesHandler(
    ICategoryRepository repository,
    CategoryMapper mapper)
    : ICommandHandler<GetCategoriesQuery, PagedResult<CategoryDto>>
{
    /// <summary>
    /// Executes the retrieval operation for a paged list of categories.
    /// </summary>
    /// <param name="query">The query parameters for filtering, sorting, and paging.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>A paged result containing category DTOs.</returns>
    public async Task<PagedResult<CategoryDto>> ExecuteAsync(GetCategoriesQuery query, CancellationToken ct)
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

        var result = await repository.GetListAsync(options, ct).ConfigureAwait(false);
        return mapper.ToDto(result);
    }
}
