// -----------------------------------------------------------------------------------
// Filename: ProductConfiguration.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetCa.Modules.Base.Application.Common.Extensions;

namespace NetCa.Modules.Catalog.Infrastructure.Persistence.Configurations;

/// <summary>
/// ProductConfiguration
/// </summary>
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <summary>
    /// Configure
    /// </summary>
    /// <param name="builder"></param>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ApplyAuditConventions();
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.Price).HasColumnType("decimal(18,2)");
    }
}
