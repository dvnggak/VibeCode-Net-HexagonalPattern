// -----------------------------------------------------------------------------------
// Filename: DeleteOldChangeLogsHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Models;

namespace NetCa.Modules.ChangesLog.Application.UseCases.Commands.DeleteOldChangeLogs;

/// <summary>
/// Handler for <see cref="DeleteOldChangeLogsCommand"/>.
/// </summary>
/// <param name="repository">The changelog repository.</param>
/// <param name="appSetting">Application settings.</param>
public sealed class DeleteOldChangeLogsHandler(IChangeLogRepository repository, AppSetting appSetting)
    : ICommandHandler<DeleteOldChangeLogsCommand, int>
{
    /// <summary>
    /// Executes the command to delete old change logs.
    /// </summary>
    /// <param name="cmd">The command containing optional retention days override.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The number of records deleted.</returns>
    public async Task<int> ExecuteAsync(DeleteOldChangeLogsCommand cmd, CancellationToken ct)
    {
        var retentionDays = cmd.RetentionDays ?? appSetting.DatabaseSettings.AuditRetentionDays;

        if (retentionDays <= 0)
        {
            // Cleanup is disabled
            return 0;
        }

        var cutoffDate = DateTimeOffset.UtcNow.AddDays(-retentionDays);
        return await repository.DeleteOlderThanAsync(cutoffDate, ct).ConfigureAwait(false);
    }
}
