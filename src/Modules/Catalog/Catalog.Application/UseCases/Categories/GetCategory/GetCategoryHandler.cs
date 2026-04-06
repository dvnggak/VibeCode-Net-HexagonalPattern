// -----------------------------------------------------------------------------------
// Filename: GetCategoryHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.GetCategory;

/// <summary>
/// Handler for GetCategoryQuery.
/// </summary>
public sealed class GetCategoryHandler(
    ICategoryRepository repository,
    CategoryMapper mapper)
    : ICommandHandler<GetCategoryQuery, CategoryDto?>
{
    /// <summary>
    /// Executes the retrieval operation for a single category.
    /// </summary>
    /// <param name="query">The query containing the category identifier.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>The category DTO if found; otherwise, null.</returns>
    public async Task<CategoryDto?> ExecuteAsync(GetCategoryQuery query, CancellationToken ct)
    {
        var entity = await repository.GetByIdAsync(query.Id, ct).ConfigureAwait(false);
        return entity is null ? null : mapper.ToDto(entity);
    }
}
