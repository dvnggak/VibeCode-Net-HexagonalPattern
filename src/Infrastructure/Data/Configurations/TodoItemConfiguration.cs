// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NetCa.Infrastructure.Data.Configurations;

/// <summary>
/// TodoItemConfiguration
/// </summary>
public class TodoItemConfiguration : AuditTableConfiguration<TodoItem>
{
    /// <summary>
    /// Configure TodoItem
    /// </summary>
    /// <param name="builder"></param>
    public override void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.Property(x => x.Title)
            .HasColumnType("varchar(100)")
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasColumnType("varchar(255)")
            .HasMaxLength(255);

        builder.Property(x => x.StartDate)
            .HasColumnType("date");

        base.Configure(builder);
    }
}
