// -----------------------------------------------------------------------------------
// Filename: ChangesLogDbContext.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using NetCa.Modules.ChangesLog.Domain.Entities;

namespace NetCa.Modules.ChangesLog.Infrastructure.Persistence;

/// <summary>
/// DbContext for ChangesLog module.
/// </summary>
public sealed class ChangesLogDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangesLogDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to use.</param>
    public ChangesLogDbContext(DbContextOptions<ChangesLogDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the change logs.
    /// </summary>
    public DbSet<ChangeLog> ChangeLogs => Set<ChangeLog>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChangesLogDbContext).Assembly);
    }
}
