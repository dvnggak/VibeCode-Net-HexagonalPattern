// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain.Repositories;

/// <summary>
/// Repository port for Category operations.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="category">The category entity to create.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The created category.</returns>
    Task<Category> CreateAsync(Category category, CancellationToken ct);

    /// <summary>
    /// Gets a category by its identifier.
    /// </summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The category if found; otherwise, null.</returns>
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>
    /// Gets a paged list of categories matching the provided query options.
    /// </summary>
    /// <param name="options">The query options for filtering, sorting, and paging.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A paged result containing categories.</returns>
    Task<PagedResult<Category>> GetListAsync(QueryOptions options, CancellationToken ct);

    /// <summary>
    /// Updates an existing category.
    /// </summary>
    /// <param name="category">The category entity with updated values.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The updated category.</returns>
    Task<Category> UpdateAsync(Category category, CancellationToken ct);

    /// <summary>
    /// Soft deletes a category.
    /// </summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="deletedBy">The user who performed the deletion.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>True if the category was soft-deleted; otherwise, false.</returns>
    Task<bool> SoftDeleteAsync(Guid id, string? deletedBy, CancellationToken ct);

    /// <summary>
    /// Restores a soft-deleted category.
    /// </summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>True if the category was restored; otherwise, false.</returns>
    Task<bool> RestoreAsync(Guid id, CancellationToken ct);
}
