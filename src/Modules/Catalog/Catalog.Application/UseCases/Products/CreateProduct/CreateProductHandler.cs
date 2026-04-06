// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;
using NetCa.Modules.Catalog.Domain.ValueObjects;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.CreateProduct;

/// <summary>
/// Handler for CreateProductCommand.
/// </summary>
public sealed class CreateProductHandler(
    IProductRepository repository,
    ProductMapper mapper)
    : ICommandHandler<CreateProductCommand, ProductDto>
{
    /// <summary>
    /// Executes the command to create a new product.
    /// </summary>
    /// <param name="cmd">The create command.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The created product DTO.</returns>
    public async Task<ProductDto> ExecuteAsync(CreateProductCommand cmd, CancellationToken ct)
    {
        // Use entity factory method for rich domain model
        var product = Product.Create(
            new ProductName(cmd.Name),
            new Price(cmd.Price),
            new CategoryId(cmd.CategoryId),
            cmd.Description);

        var created = await repository.CreateAsync(product, ct).ConfigureAwait(false);
        return mapper.ToDto(created);
    }
}
