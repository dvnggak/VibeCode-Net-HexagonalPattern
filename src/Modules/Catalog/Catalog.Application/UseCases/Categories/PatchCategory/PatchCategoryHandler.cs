// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.PatchCategory;

/// <summary>
/// Handler for PatchCategoryCommand.
/// </summary>
public sealed class PatchCategoryHandler(
    ICategoryRepository repository,
    CategoryMapper mapper)
    : ICommandHandler<PatchCategoryCommand, CategoryDto>
{
    /// <summary>
    /// Executes the partial update operation for a category.
    /// </summary>
    /// <param name="cmd">The patch command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The updated category DTO.</returns>
    public async Task<CategoryDto> ExecuteAsync(PatchCategoryCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.Id, ct).ConfigureAwait(false);
        Guard.Against.NotFound(cmd.Id, existing);

        if (cmd.Name is not null)
        {
            existing.UpdateName(new CategoryName(cmd.Name));
        }

        if (cmd.Description is not null)
        {
            existing.UpdateDescription(cmd.Description);
        }

        if (cmd.IsActive.HasValue)
        {
            if (cmd.IsActive.Value && !existing.IsActive)
            {
                existing.Activate();
            }
            else if (!cmd.IsActive.Value && existing.IsActive)
            {
                existing.Deactivate();
            }
        }

        var saved = await repository.UpdateAsync(existing, ct).ConfigureAwait(false);
        return mapper.ToDto(saved);
    }
}
