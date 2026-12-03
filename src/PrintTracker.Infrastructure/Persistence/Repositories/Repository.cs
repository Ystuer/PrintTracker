using Microsoft.EntityFrameworkCore;
using PrintTracker.Application.Abstractions.Persistence;

namespace PrintTracker.Infrastructure.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> Set;
    public Repository(AppDbContext dbContext)
    {
        Context = dbContext;
        Set = dbContext.Set<T>();
    }
    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) => await Set.FindAsync([id], ct);
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) => await Set.ToListAsync(ct);
    public void Add(T entity) => Set.Add(entity);
    public void Remove(T entity) => Set.Remove(entity);
}
