using Microsoft.EntityFrameworkCore;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Infrastructure.Persistence.Repositories;

public class PrintJobRepository : Repository<PrintJob>, IPrintJobRepository
{
    public PrintJobRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<PrintJob?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await Set
            .Include(pj => pj.Printer)
            .Include(pj => pj.Filament)
            .Include(pj => pj.History)
            .FirstOrDefaultAsync(pj => pj.Id == id, ct);
    }

    public async Task<IReadOnlyList<PrintJob>> GetByStatusAsync(PrintJobStatus status, CancellationToken ct = default)
    {
        return await Set
            .Where(pj => pj.JobStatus == status)
            .ToListAsync(ct);
    }
}
