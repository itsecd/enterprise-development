using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными блюд в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class DishRepository(FoodDeliveryDbContext context) : IRepository<Dish>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Dish>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Dishes.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Dish?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Dishes.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<Dish, bool>> predicate, CancellationToken cancellationToken)
        => context.Dishes.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<Dish> AddAsync(Dish entity, CancellationToken cancellationToken)
    {
        context.Dishes.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Dish entity, CancellationToken cancellationToken)
    {
        var existing = await context.Dishes.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        entity.Id = id;
        var entry = context.Entry(existing);
        entry.CurrentValues.SetValues(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.Dishes.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
