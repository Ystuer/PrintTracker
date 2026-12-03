using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.Abstractions.Persistence;

public interface IFilamentRepository : IRepository<Filament>
{
    Task<Filament?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Filament>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Filament>> GetLowStockAsync(double tresholdGrams, CancellationToken ct = default);
    void Add(Filament entity);
    void Remove(Filament entity);
}
