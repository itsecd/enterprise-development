using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;
using FoodDelivery.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EFCore.Repositories;

/// <summary>
/// Асинхронная реализация обобщённого репозитория на базе Entity Framework Core и PostgreSQL.
/// </summary>
public class EfRepository<TEntity>(FoodDeliveryDbContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await BuildQueryWithIncludes().AsNoTracking().ToListAsync(cancellationToken);

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await BuildQueryWithIncludes().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        NormalizeEntityDates(entity);

        if (entity is Order order && order.Dishes.Count > 0)
        {
            var dishIds = order.Dishes.Select(d => d.Id).ToList();
            order.Dishes = await context.Dishes
                .Where(d => dishIds.Contains(d.Id))
                .ToListAsync(cancellationToken);
        }

        await _dbSet.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(entity.Id, cancellationToken) ?? entity;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        NormalizeEntityDates(entity);

        var existing = await BuildQueryWithIncludes().FirstOrDefaultAsync(e => e.Id == entity.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        context.Entry(existing).CurrentValues.SetValues(entity);

        if (existing is Order existingOrder && entity is Order updatedOrder)
        {
            var dishIds = updatedOrder.Dishes.Select(d => d.Id).ToList();
            existingOrder.Dishes.Clear();
            var dishes = await context.Dishes
                .Where(d => dishIds.Contains(d.Id))
                .ToListAsync(cancellationToken);
            existingOrder.Dishes.AddRange(dishes);
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _dbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (existing is not null)
        {
            _dbSet.Remove(existing);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private IQueryable<TEntity> BuildQueryWithIncludes()
    {
        IQueryable<TEntity> query = _dbSet;

        if (typeof(TEntity) == typeof(Dish))
        {
            query = ((IQueryable<Dish>)query)
                .Include(d => d.Category)
                .Include(d => d.Restaurant)
                .Cast<TEntity>();
        }
        else if (typeof(TEntity) == typeof(Order))
        {
            query = ((IQueryable<Order>)query)
                .Include(o => o.Client)
                .Include(o => o.Restaurant)
                .Include(o => o.Dishes)
                    .ThenInclude(d => d.Category)
                .Cast<TEntity>();
        }

        return query;
    }

    private static void NormalizeEntityDates(TEntity entity)
    {
        if (entity is Order order)
        {
            if (order.OrderDateTime.Kind == DateTimeKind.Unspecified)
            {
                order.OrderDateTime = DateTime.SpecifyKind(order.OrderDateTime, DateTimeKind.Utc);
            }

            if (order.DeliveryDateTime is { Kind: DateTimeKind.Unspecified } delivery)
            {
                order.DeliveryDateTime = DateTime.SpecifyKind(delivery, DateTimeKind.Utc);
            }
        }
    }
}