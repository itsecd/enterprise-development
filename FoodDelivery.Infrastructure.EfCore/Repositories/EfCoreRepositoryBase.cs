using FoodDelivery.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// Базовый EF Core-репозиторий для доменных сущностей с целочисленным идентификатором.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <param name="context">Контекст базы данных.</param>
public abstract class EfCoreRepositoryBase<TEntity>(FoodDeliveryDbContext context) : IRepository<TEntity, int>
    where TEntity : class
{
    /// <summary>
    /// Контекст базы данных EF Core.
    /// </summary>
    protected FoodDeliveryDbContext Context { get; } = context;

    /// <summary>
    /// Набор сущностей <typeparamref name="TEntity"/> в контексте.
    /// </summary>
    protected DbSet<TEntity> DbSet => Context.Set<TEntity>();

    /// <inheritdoc />
    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        return await DbSet.ToListAsync();
    }

    /// <inheritdoc />
    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        return await DbSet.FindAsync(id);
    }

    /// <inheritdoc />
    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    /// <inheritdoc />
    public virtual async Task<TEntity> UpdateAsync(int id, TEntity entity)
    {
        var existing = await DbSet.FindAsync(id)
            ?? throw new KeyNotFoundException($"Сущность типа {typeof(TEntity).Name} с идентификатором {id} не найдена.");

        Context.Entry(existing).CurrentValues.SetValues(entity);
        await Context.SaveChangesAsync();
        return existing;
    }

    /// <inheritdoc />
    public virtual async Task<bool> DeleteAsync(int id)
    {
        var deletedRows = await DbSet
            .Where(entity => EF.Property<int>(entity, "Id") == id)
            .ExecuteDeleteAsync();

        return deletedRows > 0;
    }
}
