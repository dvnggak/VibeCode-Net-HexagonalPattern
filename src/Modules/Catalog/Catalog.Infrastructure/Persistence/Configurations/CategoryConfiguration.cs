// -----------------------------------------------------------------------------------
// Filename: CategoryConfiguration.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCa.Modules.Base.Application.Common.Extensions;

namespace NetCa.Modules.Catalog.Infrastructure.Persistence.Configurations;

/// <summary>
/// CategoryConfiguration
/// </summary>
public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    /// <summary>
    /// Configure
    /// </summary>
    /// <param name="builder"></param>
    public void Configure(EntityTypeBuilder<Category> builder)

    {
        builder.ApplyAuditConventions();
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(1000);

        builder.HasMany(e => e.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
