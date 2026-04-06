// -----------------------------------------------------------------------------------
// Filename: DeleteOldChangeLogsCommand.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.ChangesLog.Application.UseCases.Commands.DeleteOldChangeLogs;

/// <summary>
/// Command to delete old change log records based on retention policy.
/// </summary>
/// <param name="RetentionDays">
/// The number of days to retain. Records older than this will be deleted.
/// If null, uses the value from AppSetting.DatabaseSettings.AuditRetentionDays.
/// </param>
public sealed record DeleteOldChangeLogsCommand(int? RetentionDays = null) : ICommand<int>;
