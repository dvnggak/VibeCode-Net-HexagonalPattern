// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Repositories;

/// <summary>
/// Repository port for Product operations.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="product">The product entity to create.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The created product.</returns>
    Task<Product> CreateAsync(Product product, CancellationToken ct);

    /// <summary>
    /// Gets a product by its identifier.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The product if found; otherwise, null.</returns>
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>
    /// Gets a paged list of products matching the provided query options.
    /// </summary>
    /// <param name="options">The query options for filtering, sorting, and paging.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A paged result containing products.</returns>
    Task<PagedResult<Product>> GetListAsync(QueryOptions options, CancellationToken ct);

    /// <summary>
    /// Gets a paged list of products matching the provided query options and category filter.
    /// </summary>
    /// <param name="options">The query options for filtering, sorting, and paging.</param>
    /// <param name="categoryId">Optional category identifier to filter by.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A paged result containing products.</returns>
    Task<PagedResult<Product>> GetListAsync(QueryOptions options, Guid? categoryId, CancellationToken ct);

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="product">The product entity with updated values.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The updated product.</returns>
    Task<Product> UpdateAsync(Product product, CancellationToken ct);

    /// <summary>
    /// Soft deletes a product.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="deletedBy">The user who performed the deletion.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>True if the product was soft-deleted; otherwise, false.</returns>
    Task<bool> SoftDeleteAsync(Guid id, string? deletedBy, CancellationToken ct);

    /// <summary>
    /// Restores a soft-deleted product.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>True if the product was restored; otherwise, false.</returns>
    Task<bool> RestoreAsync(Guid id, CancellationToken ct);
}
