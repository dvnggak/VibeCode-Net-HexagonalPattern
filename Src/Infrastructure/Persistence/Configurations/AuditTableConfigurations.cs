using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MsCbm.Domain.Common;

namespace MsCbm.Infrastructure.Persistence.Configurations;

/// <summary>
/// AuditTableConfigurations
/// </summary>
/// <typeparam name="TBase"></typeparam>
public abstract class AuditTableConfigurations<TBase> : IEntityTypeConfiguration<TBase>
    where TBase : AuditTableEntity
{
    /// <summary>
    /// Configure for all entities
    /// </summary>
    /// <param name="builder"></param>
    public virtual void Configure(EntityTypeBuilder<TBase> builder)
    {
        builder.HasQueryFilter(e => e.IsActive.Value);

        builder.Property(e => e.IsActive)
            .HasColumnType("bool")
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedBy)
            .HasColumnType("varchar(150)")
            .HasMaxLength(150);

        builder.Property(e => e.CreatedDate)
            .HasColumnType("timestamp")
            .HasDefaultValueSql("now()");

        builder.Property(e => e.UpdatedBy)
            .HasColumnType("varchar(150)")
            .HasMaxLength(150);

        builder.Property(e => e.UpdatedDate)
            .HasColumnType("timestamp")
            .HasDefaultValueSql("now()");

        builder.HasIndex(b => b.IsActive);
    }
}