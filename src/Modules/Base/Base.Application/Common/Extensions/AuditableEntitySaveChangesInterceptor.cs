// -----------------------------------------------------------------------------------
// Filename: AuditableEntitySaveChangesInterceptor.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NetCa.Modules.Base.Application.Common.Identity;

namespace NetCa.Modules.Base.Application.Common.Extensions;

/// <summary>
/// Interceptor for setting audit fields on entities before saving changes.
/// </summary>
public sealed class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private const string SystemActor = "system";
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditableEntitySaveChangesInterceptor"/> class.
    /// </summary>
    /// <param name="currentUser"></param>
    public AuditableEntitySaveChangesInterceptor(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    /// <summary>
    /// SavingChanges
    /// </summary>
    /// <param name="eventData"></param>
    /// <param name="result"></param>
    /// <returns></returns>
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result
    )
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <summary>
    /// SavingChangesAsync
    /// </summary>
    /// <param name="eventData"></param>
    /// <param name="result"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        string actor;
        if (!string.IsNullOrWhiteSpace(_currentUser.UserName))
        {
            actor = _currentUser.UserName;
        }
        else if (!string.IsNullOrWhiteSpace(_currentUser.Email))
        {
            actor = _currentUser.Email;
        }
        else
        {
            actor = GetFallbackActor();
        }

        foreach (var entry in context.ChangeTracker.Entries<BaseAuditableEntity<Guid>>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                {
                    entry.Entity.CreatedAt ??= now;
                    if (string.IsNullOrWhiteSpace(entry.Entity.CreatedBy))
                    {
                        entry.Entity.CreatedBy = actor;
                    }

                    break;
                }

                case EntityState.Modified:
                {
                    entry.Entity.UpdatedAt = now;
                    if (string.IsNullOrWhiteSpace(entry.Entity.UpdatedBy))
                    {
                        entry.Entity.UpdatedBy = actor;
                    }

                    break;
                }

                case EntityState.Detached:
                case EntityState.Unchanged:
                case EntityState.Deleted:
                    break;
            }
        }
    }

    private string GetFallbackActor()
    {
        return !string.IsNullOrWhiteSpace(_currentUser.UserId) ? _currentUser.UserId! : SystemActor;
    }
}
