// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.UpdateProduct;

/// <summary>
/// Handler for UpdateProductCommand.
/// </summary>
public sealed class UpdateProductHandler(
    IProductRepository repository,
    ProductMapper mapper)
    : ICommandHandler<UpdateProductCommand, ProductDto>
{
    /// <summary>
    /// Executes the update operation for a product.
    /// </summary>
    /// <param name="cmd">The update command containing product data.</param>
    /// <param name="ct">The cancellation token for the operation.</param>
    /// <returns>Result containing the updated product DTO.</returns>
    public async Task<ProductDto> ExecuteAsync(UpdateProductCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.Id, ct).ConfigureAwait(false);
        Guard.Against.NotFound(cmd.Id, existing);

        // Use entity behavior methods for rich domain model
        existing.UpdateName(new ProductName(cmd.Name));
        existing.UpdatePrice(new Price(cmd.Price));
        existing.UpdateDescription(cmd.Description);
        existing.ChangeCategory(new CategoryId(cmd.CategoryId));

        var saved = await repository.UpdateAsync(existing, ct).ConfigureAwait(false);
        return mapper.ToDto(saved);
    }
}
