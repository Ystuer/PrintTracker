using Microsoft.EntityFrameworkCore;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Filament> Filaments { get; set; } = null!;
    public DbSet<Printer> Printers { get; set; } = null!;
    public DbSet<PrintJob> PrintJobs { get; set; } = null!;
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
