using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.Abstractions.Persistence;

public interface IPrinterRepository : IRepository<Printer>
{
    Task<Printer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Printer>> GetAllAsync(CancellationToken ct = default);
    void Add(Printer entity);
    void Remove(Printer entity);
}
