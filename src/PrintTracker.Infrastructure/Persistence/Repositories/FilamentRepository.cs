using Microsoft.EntityFrameworkCore;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence.Repositories;

public class FilamentRepository : Repository<Filament>, IFilamentRepository
{
    public FilamentRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Filament>> GetLowStockAsync(double thresholdGrams, CancellationToken ct = default)
    {
        return await Set.Where(f => f.RemainingWeightGrams < thresholdGrams).ToListAsync(ct);
    }
}
