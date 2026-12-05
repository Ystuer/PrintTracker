using PrintTracker.Application.Abstractions.Events;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Domain.Common;

namespace PrintTracker.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public UnitOfWork(AppDbContext dbContext, IDomainEventDispatcher dispatcher)
    {
        _context = dbContext;
        _dispatcher = dispatcher;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var entities = _context.ChangeTracker.Entries<Entity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();
        
        var events = entities.SelectMany(e => e.DomainEvents)
            .ToList();
        
        entities.ForEach(e => e.ClearDomainEvents());

        var result = await _context.SaveChangesAsync(ct);

        await _dispatcher.DispatchAsync(events ,ct);

        return result;
    }
}
