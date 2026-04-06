// -----------------------------------------------------------------------------------
// Filename: ChangeLogInterceptor.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using NetCa.Modules.Base.Application.Common.Identity;
using NetCa.Modules.Base.Application.Common.Models;
using NetCa.Modules.ChangesLog.Domain.Entities;
using NetCa.Modules.ChangesLog.Infrastructure.Persistence;

namespace NetCa.Modules.ChangesLog.Infrastructure.Interceptors;

/// <summary>
/// Interceptor to log changes to entities.
/// </summary>
public sealed class ChangeLogInterceptor : SaveChangesInterceptor
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AppSetting _appSetting;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogInterceptor"/> class.
    /// </summary>
    /// <param name="serviceProvider"></param>
    /// <param name="appSetting"></param>
    /// <param name="currentUser"></param>
    public ChangeLogInterceptor(IServiceProvider serviceProvider, AppSetting appSetting, ICurrentUser currentUser)
    {
        _serviceProvider = serviceProvider;
        _appSetting = appSetting;
        _currentUser = currentUser;
    }

    /// <inheritdoc/>
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        await LogChangesAsync(eventData.Context, cancellationToken).ConfigureAwait(false);
        return await base.SavingChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        LogChangesAsync(eventData.Context).GetAwaiter().GetResult();
        return base.SavingChanges(eventData, result);
    }

    private async Task LogChangesAsync(DbContext? context, CancellationToken cancellationToken = default)
    {
        switch (context)
        {
            case null:
            case ChangesLogDbContext:
                return;
        }

        var listenStates = _appSetting.DatabaseSettings.AuditStates;
        if (listenStates.Count == 0)
        {
            return;
        }

        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not ChangeLog &&
                        e.State != EntityState.Detached &&
                        e.State != EntityState.Unchanged)
            .ToList();

        if (entries.Count == 0)
        {
            return;
        }

        var logs = new List<ChangeLog>();
        var now = DateTimeOffset.UtcNow;
        var userId = _currentUser.UserId;

        foreach (var entry in entries)
        {
            var stateName = entry.State.ToString();
            if (!listenStates.Contains(stateName))
            {
                continue;
            }

            var tableName = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name;

            // Recursion guard redundant if types are checked, but good for table name check
            if (tableName == "ChangeLogs")
            {
                continue;
            }

            // Extract Primary Key
            var primaryKey = GetPrimaryKey(entry);

            var (oldValues, newValues, affectedColumns) = GetValues(entry);

            if (string.IsNullOrEmpty(oldValues) && string.IsNullOrEmpty(newValues))
            {
                continue;
            }

            logs.Add(new ChangeLog
            {
                Id = Guid.NewGuid(),
                TableName = tableName,
                PrimaryKey = primaryKey,
                Type = stateName,
                OldValues = oldValues,
                NewValues = newValues,
                AffectedColumns = affectedColumns,
                UserId = userId ?? "System",
                Timestamp = now
            });
        }

        if (logs.Count > 0)
        {
            // Use a separate scope/context to save logs to ensure we don't mess with the current transaction
            // or if we want to save even if main transaction fails?
            // Usually, audit logs should be part of the same transaction or eventually consistent.
            // If we want same transaction (atomic), we need to add these entities to the CURRENT context if it supports it?
            // BUT ChangesLog has its own DbContext.
            // So we must use a separate DbContext.
            // Note: If the main transaction rolls back, these logs might still persist if we save them now, UNLESS we enlist in the same transaction.
            // Since we use different DbContexts, ensuring atomic transaction requires sharing the DB connection and transaction.

            // For simplicity in this implementation, we will save them immediately.
            // If strict atomicity is required, we'd need to share the DbConnection.
            using var scope = _serviceProvider.CreateScope();
            var logContext = scope.ServiceProvider.GetRequiredService<ChangesLogDbContext>();

            // Ensure database exists (for testing/simple setup) - usually handled by migrations
            await logContext.ChangeLogs.AddRangeAsync(logs, cancellationToken).ConfigureAwait(false);
            await logContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static string GetPrimaryKey(EntityEntry entry)
    {
        var primaryKey = entry.Metadata.FindPrimaryKey();
        if (primaryKey == null)
        {
            return "Unknown";
        }

        var keyProperties = primaryKey.Properties;
        if (keyProperties.Count == 1)
        {
            // Single PK - return value directly
            var prop = entry.Property(keyProperties[0].Name);
            return prop.CurrentValue?.ToString() ?? "Unknown";
        }

        // Composite PK - serialize as JSON object
        var keyValues = new Dictionary<string, object?>();
        foreach (var keyProp in keyProperties.Select(x => x.Name))
        {
            var prop = entry.Property(keyProp);
            keyValues[keyProp] = prop.CurrentValue;
        }

        return JsonSerializer.Serialize(keyValues);
    }

    private static (string? OldValues, string? NewValues, string? AffectedColumns) GetValues(EntityEntry entry)
    {
        var oldValues = new Dictionary<string, object?>();
        var newValues = new Dictionary<string, object?>();
        var affected = new List<string>();

        foreach (var prop in entry.Properties)
        {
            if (prop.Metadata.IsPrimaryKey())
            {
                continue;
            }

            var propName = prop.Metadata.Name;

            switch (entry.State)
            {
                case EntityState.Added:
                    newValues[propName] = prop.CurrentValue;
                    affected.Add(propName);
                    break;

                case EntityState.Modified:
                    if (prop.IsModified)
                    {
                        oldValues[propName] = prop.OriginalValue;
                        newValues[propName] = prop.CurrentValue;
                        affected.Add(propName);
                    }

                    break;
                case EntityState.Detached:
                    break;
                case EntityState.Unchanged:
                    break;
                case EntityState.Deleted:
                    break;
            }
        }

        var oldJson = oldValues.Count > 0 ? JsonSerializer.Serialize(oldValues) : null;
        var newJson = newValues.Count > 0 ? JsonSerializer.Serialize(newValues) : null;
        var affectedJson = affected.Count > 0 ? JsonSerializer.Serialize(affected) : null;

        return (oldJson, newJson, affectedJson);
    }
}
