using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence.Configurations;

public class PrintJobConfiguration : IEntityTypeConfiguration<PrintJob>
{
    public void Configure(EntityTypeBuilder<PrintJob> builder)
    {
        builder.HasKey(pj => pj.Id);
        builder.Property(pj => pj.ModelName).IsRequired().HasMaxLength(200);
        builder.Property(pj => pj.EstimatedGrams);
        builder.Property(pj => pj.ActualGrams);
        builder.Property(pj => pj.JobStatus).IsRequired().HasConversion<string>();
        builder.Property(pj => pj.FailureReason).HasMaxLength(500);
        builder.HasOne(pj => pj.Printer)
               .WithMany()
               .HasForeignKey(pj => pj.PrinterId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(pj => pj.Filament)
               .WithMany()
               .HasForeignKey(pj => pj.FilamentId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(j => j.History)
            .WithOne()
            .HasForeignKey(h => h.PrintJobId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(j => j.History)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
