// -----------------------------------------------------------------------------------
// Filename: ChangeLogRepository.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using NetCa.Modules.ChangesLog.Domain.Repositories;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence;

namespace NetCa.Modules.ChangesLog.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ChangeLog entities.
/// </summary>
public class ChangeLogRepository : IChangeLogRepository
{
    private readonly ChangesLogDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogRepository"/> class.
    /// </summary>
    /// <param name="context">The changelog database context.</param>
    public ChangeLogRepository(ChangesLogDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<int> DeleteOlderThanAsync(DateTimeOffset olderThan, CancellationToken cancellationToken = default)
    {
        // Note: SQLite has limitations with DateTimeOffset in LINQ expressions.
        // This implementation fetches all records and filters client-side.
        // For production with large datasets, consider using raw SQL or a different database.
        var allLogs = await _context.ChangeLogs
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var logsToDelete = allLogs
            .Where(x => x.Timestamp < olderThan)
            .ToList();

        if (logsToDelete.Count == 0)
        {
            return 0;
        }

        _context.ChangeLogs.RemoveRange(logsToDelete);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return logsToDelete.Count;
    }
}
