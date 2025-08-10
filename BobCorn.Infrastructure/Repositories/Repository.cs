using BobCorn.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BobCorn.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly BobCornDbContext _dbContext;
    private readonly DbSet<T> _dbSet;
    public Repository(BobCornDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<T>();
    }
    public async Task<List<T>> GetAll(CancellationToken cancellationToken)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public async Task<T?>  GetById(Guid id, CancellationToken cancellationToken)
    {
        return await _dbSet.FindAsync(id, cancellationToken);
    }

    public async Task Add(T entity, CancellationToken cancellationToken)
    {
        _dbSet.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Update(T entity, CancellationToken cancellationToken)
    {
        _dbSet.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
