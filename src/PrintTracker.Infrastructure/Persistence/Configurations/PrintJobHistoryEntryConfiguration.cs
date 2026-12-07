using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence.Configurations;

public class PrintJobHistoryEntryConfiguration : IEntityTypeConfiguration<PrintJobHistoryEntry>
{
    public void Configure(EntityTypeBuilder<PrintJobHistoryEntry> builder)
    {
        builder.HasKey(pjhe => pjhe.Id);
        builder.Property(pjhe => pjhe.Action).IsRequired().HasMaxLength(50);
        builder.Property(pjhe => pjhe.Details).HasMaxLength(500);
    }
}
