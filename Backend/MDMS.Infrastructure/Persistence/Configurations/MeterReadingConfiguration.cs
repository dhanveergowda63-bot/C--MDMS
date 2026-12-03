using MDMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MDMS.Infrastructure.Persistence.Configurations;

public class MeterReadingConfiguration
    : IEntityTypeConfiguration<MeterReading>
{
    public void Configure(
        EntityTypeBuilder<MeterReading> builder)
    {
        builder.ToTable("MeterReadings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReadingValue)
            .HasPrecision(18, 3);

        builder.Property(x => x.Consumption)
            .HasPrecision(18, 3);

        builder.Property(x => x.Source)
            .HasMaxLength(50);

        builder.Property(x => x.Notes)
            .HasMaxLength(300);

        builder.HasOne(x => x.Meter)
            .WithMany(x => x.Readings)
            .HasForeignKey(x => x.MeterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.MeterId,
            x.ReadingTimestamp
        }).IsUnique();
    }
}