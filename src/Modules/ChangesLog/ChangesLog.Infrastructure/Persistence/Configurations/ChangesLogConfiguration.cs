// -----------------------------------------------------------------------------------
// Filename: ChangesLogConfiguration.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCa.Modules.ChangesLog.Domain.Entities;

namespace NetCa.Modules.ChangesLog.Infrastructure.Persistence.Configurations;

/// <summary>
/// ChangesLogConfiguration
/// </summary>
public class ChangesLogConfiguration : IEntityTypeConfiguration<ChangeLog>
{
    /// <summary>
    /// Configure
    /// </summary>
    /// <param name="builder"></param>
    public void Configure(EntityTypeBuilder<ChangeLog> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.TableName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Type).IsRequired().HasMaxLength(20);
        builder.Property(e => e.UserId).HasMaxLength(128);
        builder.Property(e => e.PrimaryKey).IsRequired();
    }
}
