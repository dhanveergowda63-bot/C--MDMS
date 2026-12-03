using MDMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MDMS.Infrastructure.Persistence.Configurations;

public class BillDayConfiguration
    : IEntityTypeConfiguration<BillDay>
{
    public void Configure(EntityTypeBuilder<BillDay> builder)
    {
        builder.ToTable("BillDays");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reading)
            .HasPrecision(18, 3);

        builder.Property(x => x.Consumption)
            .HasPrecision(18, 3);

        builder.Property(x => x.Cost)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.Bill)
            .WithMany(x => x.BillDays)
            .HasForeignKey(x => x.BillId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.BillId,
            x.Date
        }).IsUnique();
    }
}