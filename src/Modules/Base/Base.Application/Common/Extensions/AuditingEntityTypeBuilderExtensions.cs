// -----------------------------------------------------------------------------------
// Filename: AuditingEntityTypeBuilderExtensions.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NetCa.Modules.Base.Application.Common.Extensions;

/// <summary>
/// AuditingEntityTypeBuilderExtensions
/// </summary>
public static class AuditingEntityTypeBuilderExtensions
{
    /// <summary>
    /// ApplyAuditConventions
    /// </summary>
    /// <param name="builder"></param>
    /// <typeparam name="T"></typeparam>
    public static void ApplyAuditConventions<T>(this EntityTypeBuilder<T> builder)
        where T : BaseAuditableEntity<Guid>
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(200);

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(200);

        builder.Property(e => e.DeletedBy)
            .HasMaxLength(200);

        builder.HasIndex(b => b.IsActive);
    }
}
