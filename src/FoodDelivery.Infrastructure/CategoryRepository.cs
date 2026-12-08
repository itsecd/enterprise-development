using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными категорий блюд в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class CategoryRepository(FoodDeliveryDbContext context) : IRepository<DishCategory>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<DishCategory>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Categories.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<DishCategory?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Categories.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<DishCategory, bool>> predicate, CancellationToken cancellationToken)
        => context.Categories.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<DishCategory> AddAsync(DishCategory entity, CancellationToken cancellationToken)
    {
        context.Categories.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, DishCategory entity, CancellationToken cancellationToken)
    {
        var existing = await context.Categories.FindAsync([id], cancellationToken);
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
        var entity = await context.Categories.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.Categories.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
