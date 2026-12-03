using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Infrastructure.Persistence.Repositories;

public class PrinterRepository : Repository<Printer>, IPrinterRepository
{
    public PrinterRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
