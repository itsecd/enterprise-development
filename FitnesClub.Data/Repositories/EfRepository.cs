using FitnesClub.Data.Context;
using FitnesClub.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnesClub.Data.Repositories;

/// <summary>
/// Обобщенный репозиторий Entity Framework Core для работы с сущностями в базе данных.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <param name="context">Контекст базы данных фитнес-клуба.</param>
public class EfRepository<TEntity>(FitnesClubDbContext context) : IRepository<TEntity, Guid>
    where TEntity : class, IEntity
{
    private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

    /// <inheritdoc />
    public async Task CreateAsync(TEntity entity)
    {
        if (entity.Id == Guid.Empty)
        {
            entity.Id = Guid.NewGuid();
        }

        _dbSet.Add(entity);
        await context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public Task<TEntity?> ReadAsync(Guid id)
    {
        return _dbSet.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <inheritdoc />
    public Task<List<TEntity>> ReadAllAsync()
    {
        return _dbSet.AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(TEntity entity)
    {
        var existing = await _dbSet.FirstOrDefaultAsync(e => e.Id == entity.Id);
        if (existing is not null)
        {
            context.Entry(existing).CurrentValues.SetValues(entity);
            await context.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id)
    {
        var existing = await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
        if (existing is not null)
        {
            _dbSet.Remove(existing);
            await context.SaveChangesAsync();
        }
    }
}