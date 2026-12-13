using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal abstract class EfRepository<TEntity>(AutoServiceDbContext db) : IRepository<TEntity> where TEntity : class
{
    protected IQueryable<TEntity> Entities => db.Set<TEntity>();

    protected virtual IQueryable<TEntity> Query => Entities;

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken)
    {
        return await Query.AsNoTracking().OrderBy(entity => EF.Property<int>(entity, "Id")).ToListAsync(cancellationToken);
    }

    public Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken)
    {
        return Query.SingleOrDefaultAsync(entity => EF.Property<int>(entity, "Id") == id, cancellationToken);
    }

    public void Add(TEntity entity)
    {
        db.Set<TEntity>().Add(entity);
    }

    public void Remove(TEntity entity)
    {
        db.Set<TEntity>().Remove(entity);
    }
}
