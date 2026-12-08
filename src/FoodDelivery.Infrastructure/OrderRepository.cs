using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными заказов в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class OrderRepository(FoodDeliveryDbContext context) : IRepository<Order>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Orders.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Orders.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken)
        => context.Orders.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<Order> AddAsync(Order entity, CancellationToken cancellationToken)
    {
        context.Orders.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Order entity, CancellationToken cancellationToken)
    {
        var existing = await context.Orders.FindAsync([id], cancellationToken);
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
        var entity = await context.Orders.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.Orders.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
