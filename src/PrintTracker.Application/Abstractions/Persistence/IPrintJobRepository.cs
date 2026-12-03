using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Application.Abstractions.Persistence;

public interface IPrintJobRepository : IRepository<PrintJob>
{
    Task<PrintJob?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PrintJob?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<PrintJob>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<PrintJob>> GetByStatusAsync(PrintJobStatus status, CancellationToken ct = default);
    void Add(PrintJob entity);
    void Remove(PrintJob entity);
}
