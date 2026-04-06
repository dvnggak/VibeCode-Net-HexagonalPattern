// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.UpdateCategory;

/// <summary>
/// Handler for UpdateCategoryCommand.
/// </summary>
public sealed class UpdateCategoryHandler(
    ICategoryRepository repository,
    CategoryMapper mapper)
    : ICommandHandler<UpdateCategoryCommand, CategoryDto>
{
    /// <summary>
    /// Executes the update operation for a category.
    /// </summary>
    /// <param name="cmd">The update command containing category data.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>Result containing the updated category DTO.</returns>
    public async Task<CategoryDto> ExecuteAsync(UpdateCategoryCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.Id, ct).ConfigureAwait(false);
        Guard.Against.NotFound(cmd.Id, existing);

        // Use entity behavior methods for rich domain model
        existing.UpdateName(new CategoryName(cmd.Name));
        existing.UpdateDescription(cmd.Description);

        var saved = await repository.UpdateAsync(existing, ct).ConfigureAwait(false);
        return mapper.ToDto(saved);
    }
}
