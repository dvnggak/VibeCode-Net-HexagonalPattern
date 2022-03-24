using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MsCbm.Domain.Entities;

namespace MsCbm.Infrastructure.Persistence.Configurations;

/// <summary>
/// RecievedKafkaMessagesConfigurations
/// </summary>
public class RecievedKafkaMessagesConfigurations : IEntityTypeConfiguration<RecievedKafkaMessages>
{
    /// <summary>
    /// Configure RecievedKafkaMessages
    /// </summary>
    /// <param name="builder"></param>
    public void Configure(EntityTypeBuilder<RecievedKafkaMessages> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("RecievedKafkaMessagesId")
            .HasColumnType("uuid")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Topic)
            .HasColumnType("varchar(50)")
            .HasMaxLength(50);

        builder.Property(e => e.Message)
            .HasColumnType("text");

        builder.Property(e => e.TimeIn)
            .HasColumnType("Timestamp");

        builder.Property(e => e.TimeProcess)
            .HasColumnType("Timestamp");

        builder.Property(e => e.TimeFinish)
            .HasColumnType("Timestamp");

        builder.Property(e => e.Error)
            .HasColumnType("text");

        builder.Property(e => e.InnerMessage)
            .HasColumnType("text");

        builder.Property(e => e.StackTrace)
            .HasColumnType("text");

        builder.Property(e => e.Offset)
            .HasColumnType("bigint");

        builder.Property(e => e.Partition)
            .HasColumnType("int");

        builder.Property(e => e.Status)
            .HasColumnType("int");
    }
}