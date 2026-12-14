using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными позиций заказов в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class OrderItemRepository(FoodDeliveryDbContext context) : IRepository<OrderItem>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderItem>> GetAllAsync(CancellationToken cancellationToken)
        => await context.OrderItems.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<OrderItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.OrderItems.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<OrderItem, bool>> predicate, CancellationToken cancellationToken)
        => context.OrderItems.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<OrderItem> AddAsync(OrderItem entity, CancellationToken cancellationToken)
    {
        context.OrderItems.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, OrderItem entity, CancellationToken cancellationToken)
    {
        var existing = await context.OrderItems.FindAsync([id], cancellationToken);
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
        var entity = await context.OrderItems.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.OrderItems.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
