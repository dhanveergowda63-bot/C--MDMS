using MDMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MDMS.Infrastructure.Persistence.Configurations;

public class MeterConfiguration
    : IEntityTypeConfiguration<Meter>
{
    public void Configure(EntityTypeBuilder<Meter> builder)
    {
        builder.ToTable("Meters");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MeterNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.MeterNumber)
            .IsUnique();

        builder.Property(x => x.Address)
            .HasMaxLength(300);

        builder.Property(x => x.TariffCategory)
            .HasMaxLength(50);

        builder.Property(x => x.LastReading)
            .HasPrecision(18, 3);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(x => x.Owner)
            .WithMany(x => x.Meters)
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Zone)
            .WithMany(x => x.Meters)
            .HasForeignKey(x => x.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ZoneId);
    }
}