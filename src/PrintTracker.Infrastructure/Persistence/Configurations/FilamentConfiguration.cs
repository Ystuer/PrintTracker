using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence.Configurations;

public class FilamentConfiguration : IEntityTypeConfiguration<Filament>
{
    public void Configure(EntityTypeBuilder<Filament> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Brand).IsRequired().HasMaxLength(100);
        builder.Property(f => f.Color).IsRequired().HasMaxLength(50);
        builder.Property(f => f.Material).IsRequired().HasConversion<string>();
        builder.Property(f => f.DiameterMm);
        builder.Property(f => f.SpoolWeightGrams);
        builder.Property(f => f.RemainingWeightGrams);
        builder.Property(f => f.PricePerKg).HasPrecision(10, 2);
        builder.Ignore(f => f.DomainEvents);
    }
}
