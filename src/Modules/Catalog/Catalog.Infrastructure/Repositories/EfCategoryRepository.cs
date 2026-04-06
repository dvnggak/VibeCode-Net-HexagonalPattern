// -----------------------------------------------------------------------------------
// Filename: EfCategoryRepository.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ICategoryRepository"/>.
/// </summary>
public sealed class EfCategoryRepository(CatalogDbContext db) : ICategoryRepository
{
    /// <summary>
    /// CreateAsync
    /// </summary>
    /// <param name="category"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Category> CreateAsync(Category category, CancellationToken ct)
    {
        await db.Categories.AddAsync(category, ct).ConfigureAwait(false);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return category;
    }

    /// <summary>
    /// GetByIdAsync
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Categories
            .Where(c => c.Id == id && c.DeletedAt == null)
            .FirstOrDefaultAsync(ct)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// GetListAsync
    /// </summary>
    /// <param name="options"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<PagedResult<Category>> GetListAsync(QueryOptions options, CancellationToken ct)
    {
        var query = db.Categories.AsQueryable();

        if (!options.IncludeDeleted)
        {
            query = query.Where(x => x.DeletedAt == null);
        }

        if (options.IsActive.HasValue)
        {
            query = query.Where(x => x.IsActive == options.IsActive.Value);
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

        return new PagedResult<Category> { Items = data, TotalCount = total, PageNumber = page, PageSize = pageSize };
    }

    /// <summary>
    /// UpdateAsync
    /// </summary>
    /// <param name="category"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<Category> UpdateAsync(Category category, CancellationToken ct)
    {
        db.Categories.Update(category);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return category;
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
        var item = await db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct).ConfigureAwait(false);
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
        var item = await db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct).ConfigureAwait(false);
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
