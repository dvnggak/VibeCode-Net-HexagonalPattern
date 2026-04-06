// -----------------------------------------------------------------------------------
// Filename: IChangeLogRepository.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.ChangesLog.Domain.Repositories;

/// <summary>
/// Repository interface for ChangeLog entities.
/// </summary>
public interface IChangeLogRepository
{
    /// <summary>
    /// Deletes all change logs older than the specified date.
    /// </summary>
    /// <param name="olderThan">The cutoff date. Records with Timestamp before this will be deleted.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of records deleted.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset olderThan, CancellationToken cancellationToken = default);
}
