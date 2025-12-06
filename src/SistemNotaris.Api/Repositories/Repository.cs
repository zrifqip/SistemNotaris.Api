using Microsoft.EntityFrameworkCore;
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Repositories;

internal abstract class Repository<TEntity, TId>
    where TEntity : Entity<TId>
{
    protected readonly ApplicationDbContext DbContext;

    protected Repository(ApplicationDbContext dbContext)
    {
        DbContext = dbContext;
    }
    public virtual async Task<TEntity?> GetByIdAsync(
        TId id)
    {
        return await DbContext
            .Set<TEntity>()
            .FirstOrDefaultAsync(entity => entity.Id.Equals(id));
    }
    public virtual async Task<List<TEntity>> GetAllAsync()
    {
        return await DbContext
            .Set<TEntity>()
            .ToListAsync();
    }
    public void Update(TEntity entity)
    {
        DbContext.Update(entity);
    }
    public void Add(TEntity entity)
    {
        DbContext.Add(entity);
        
    }
    public void Delete(TEntity entity)
    {
        DbContext.Remove(entity);
    }
}