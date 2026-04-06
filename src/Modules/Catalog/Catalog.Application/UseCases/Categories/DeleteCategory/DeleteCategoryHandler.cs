// -----------------------------------------------------------------------------------
// Filename: DeleteCategoryHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.DeleteCategory;

/// <summary>
/// Handler for DeleteCategoryCommand.
/// </summary>
public sealed class DeleteCategoryHandler(ICategoryRepository repository)
    : ICommandHandler<DeleteCategoryCommand, bool>
{
    /// <summary>
    /// Executes the soft-delete operation for a category.
    /// </summary>
    /// <param name="cmd">The delete command containing the category identifier and actor.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>True if the category was soft-deleted; otherwise, false.</returns>
    public async Task<bool> ExecuteAsync(DeleteCategoryCommand cmd, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(cmd.Id, ct).ConfigureAwait(false);

        if (category is null)
        {
            return false;
        }

        // Use entity behavior for soft-delete
        category.SoftDelete(cmd.DeletedBy);
        await repository.UpdateAsync(category, ct).ConfigureAwait(false);
        return true;
    }
}
