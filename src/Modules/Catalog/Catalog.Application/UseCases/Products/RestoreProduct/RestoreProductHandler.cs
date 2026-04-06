// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.RestoreProduct;

/// <summary>
/// Handler for RestoreProductCommand.
/// </summary>
public sealed class RestoreProductHandler(IProductRepository repository)
    : ICommandHandler<RestoreProductCommand, bool>
{
    /// <summary>
    /// Executes the restore operation for a product.
    /// </summary>
    /// <param name="cmd">The restore command containing the product identifier.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>True if the product was restored; otherwise, false.</returns>
    public async Task<bool> ExecuteAsync(RestoreProductCommand cmd, CancellationToken ct)
    {
        return await repository.RestoreAsync(cmd.Id, ct).ConfigureAwait(false);
    }
}
