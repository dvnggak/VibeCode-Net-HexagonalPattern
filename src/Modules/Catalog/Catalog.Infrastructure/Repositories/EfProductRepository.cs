// -----------------------------------------------------------------------------------
// Filename: EfProductRepository.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IProductRepository"/>.
/// </summary>
public sealed class EfProductRepository(CatalogDbContext db) : IProductRepository
{
    /// <summary>
    /// CreateAsync
    /// </summary>
    /// <param name="product"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Product> CreateAsync(Product product, CancellationToken ct)
    {
        await db.Products.AddAsync(product, ct).ConfigureAwait(false);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return product;
    }

    /// <summary>
    /// GetByIdAsync
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Products
            .Include(p => p.Category)
            .Where(p => p.Id == id && p.DeletedAt == null)
            .FirstOrDefaultAsync(ct)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// GetListAsync
    /// </summary>
    /// <param name="options"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public Task<PagedResult<Product>> GetListAsync(QueryOptions options, CancellationToken ct)
    {
        return GetListAsync(options, null, ct);
    }

    /// <summary>
    /// GetListAsync with category filter
    /// </summary>
    /// <param name="options"></param>
    /// <param name="categoryId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<PagedResult<Product>> GetListAsync(QueryOptions options, Guid? categoryId, CancellationToken ct)
    {
        var query = db.Products.AsQueryable();

        if (!options.IncludeDeleted)
        {
            query = query.Where(x => x.DeletedAt == null);
        }

        if (options.IsActive.HasValue)
        {
            query = query.Where(x => x.IsActive == options.IsActive.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var term = options.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Name, $"%{term}%") ||
                (x.Description != null && EF.Functions.Like(x.Description, $"%{term}%")));
        }

        query = query.ApplySorting(options.Sorts);

        var total = await query.LongCountAsync(ct).ConfigureAwait(false);
        var pageSize = Math.Max(1, options.PageSize);
        var page = Math.Max(1, options.PageNumber);
        var data = await query.ApplyPaging(page, pageSize).ToListAsync(ct).ConfigureAwait(false);

        return new PagedResult<Product> { Items = data, TotalCount = total, PageNumber = page, PageSize = pageSize };
    }

    /// <summary>
    /// UpdateAsync
    /// </summary>
    /// <param name="product"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Product> UpdateAsync(Product product, CancellationToken ct)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return product;
    }

    /// <summary>
    /// SoftDeleteAsync
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deletedBy"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<bool> SoftDeleteAsync(Guid id, string? deletedBy, CancellationToken ct)
    {
        var item = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct).ConfigureAwait(false);
        if (item is null)
        {
            return false;
        }

        item.DeletedBy = deletedBy;
        item.DeletedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return true;
    }

    /// <summary>
    /// RestoreAsync
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<bool> RestoreAsync(Guid id, CancellationToken ct)
    {
        var item = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct).ConfigureAwait(false);
        if (item is null)
        {
            return false;
        }

        item.DeletedBy = null;
        item.DeletedAt = null;
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return true;
    }
}
