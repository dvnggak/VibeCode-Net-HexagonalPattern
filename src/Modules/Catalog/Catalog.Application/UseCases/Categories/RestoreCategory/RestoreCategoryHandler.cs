// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Categories.RestoreCategory;

/// <summary>
/// Handler for RestoreCategoryCommand.
/// </summary>
public sealed class RestoreCategoryHandler(ICategoryRepository repository)
    : ICommandHandler<RestoreCategoryCommand, bool>
{
    /// <summary>
    /// Executes the restore operation for a category.
    /// </summary>
    /// <param name="cmd">The restore command containing the category identifier.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>True if the category was restored; otherwise, false.</returns>
    public async Task<bool> ExecuteAsync(RestoreCategoryCommand cmd, CancellationToken ct)
    {
        return await repository.RestoreAsync(cmd.Id, ct).ConfigureAwait(false);
    }
}
