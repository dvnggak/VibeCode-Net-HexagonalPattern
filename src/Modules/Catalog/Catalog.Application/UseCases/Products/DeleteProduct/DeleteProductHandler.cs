// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.DeleteProduct;

/// <summary>
/// Handler for DeleteProductCommand.
/// </summary>
public sealed class DeleteProductHandler(IProductRepository repository)
    : ICommandHandler<DeleteProductCommand, bool>
{
    /// <summary>
    /// Executes the command to soft delete a Product.
    /// </summary>
    /// <param name="cmd">The delete command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>True if deleted, false otherwise.</returns>
    public async Task<bool> ExecuteAsync(DeleteProductCommand cmd, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(cmd.Id, ct).ConfigureAwait(false);

        if (product is null)
        {
            return false;
        }

        // Use entity behavior for soft-delete
        product.SoftDelete(cmd.DeletedBy);
        await repository.UpdateAsync(product, ct).ConfigureAwait(false);
        return true;
    }
}
