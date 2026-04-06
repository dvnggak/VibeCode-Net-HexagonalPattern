// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Catalog.Application.Common.Mappers;
using NetCa.Modules.Catalog.Domain.Repositories;

namespace NetCa.Modules.Catalog.Application.UseCases.Products.GetProduct;

/// <summary>
/// Handler for GetProductQuery.
/// </summary>
public sealed class GetProductHandler(
    IProductRepository repository,
    ProductMapper mapper)
    : ICommandHandler<GetProductQuery, ProductDto?>
{
    /// <summary>
    /// Executes the query to retrieve a Product by its Id.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<ProductDto?> ExecuteAsync(GetProductQuery query, CancellationToken ct)
    {
        var entity = await repository.GetByIdAsync(query.Id, ct).ConfigureAwait(false);
        return entity is null ? null : mapper.ToDto(entity);
    }
}
