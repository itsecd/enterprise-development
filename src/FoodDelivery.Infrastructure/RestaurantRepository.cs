using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными ресторанов в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class RestaurantRepository(FoodDeliveryDbContext context) : IRepository<Restaurant>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Restaurant>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Restaurants.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Restaurant?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Restaurants.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<Restaurant, bool>> predicate, CancellationToken cancellationToken)
        => context.Restaurants.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<Restaurant> AddAsync(Restaurant entity, CancellationToken cancellationToken)
    {
        context.Restaurants.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Restaurant entity, CancellationToken cancellationToken)
    {
        var existing = await context.Restaurants.FindAsync([id], cancellationToken);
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
        var entity = await context.Restaurants.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.Restaurants.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
