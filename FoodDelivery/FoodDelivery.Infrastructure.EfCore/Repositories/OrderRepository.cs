using FoodDelivery.Domain.Models;
using FoodDelivery.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>Хранит заказы и их позиции в MySQL</summary>
/// <param name="context">Контекст базы данных</param>
public sealed class OrderRepository(FoodDeliveryDbContext context)
    : EfCoreRepository<Order>(context), IOrderRepository
{
    /// <inheritdoc/>
    protected override IQueryable<Order> Query => Context.Orders
        .Include(order => order.Customer)
        .Include(order => order.Restaurant)
        .Include(order => order.Items);

    /// <inheritdoc/>
    public override async Task<bool> UpdateAsync(Order entity, CancellationToken cancellationToken = default)
    {
        var query = Context.Orders.Where(order => order.Id == entity.Id);
        var count = await FoodDeliveryDbContext.ExecuteWriteAsync(() => query.ExecuteUpdateAsync(
            setters => setters
                .SetProperty(order => order.CreatedAt, entity.CreatedAt)
                .SetProperty(order => order.DeliveredAt, entity.DeliveredAt)
                .SetProperty(order => order.CustomerId, entity.CustomerId)
                .SetProperty(order => order.RestaurantId, entity.RestaurantId),
            cancellationToken));

        return count > 0;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(
        int customerId, CancellationToken cancellationToken = default)
    {
        return await Query.Where(order => order.CustomerId == customerId)
            .OrderBy(order => order.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Order>> GetByRestaurantAsync(
        int restaurantId, CancellationToken cancellationToken = default)
    {
        return await Query.Where(order => order.RestaurantId == restaurantId)
            .OrderBy(order => order.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderItem>?> GetItemsAsync(
        int orderId, CancellationToken cancellationToken = default)
    {
        if (!await Context.Orders.AnyAsync(order => order.Id == orderId, cancellationToken))
        {
            return null;
        }

        return await Context.OrderItems.Include(item => item.Dish)
            .Where(item => item.OrderId == orderId)
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OrderItem?> GetItemAsync(
        int orderId, int itemId, CancellationToken cancellationToken = default)
    {
        return Context.OrderItems.Include(item => item.Dish)
            .FirstOrDefaultAsync(item => item.OrderId == orderId && item.Id == itemId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<OrderItem?> AddItemAsync(
        int orderId, OrderItem item, CancellationToken cancellationToken = default)
    {
        if (await Context.Orders.FindAsync([orderId], cancellationToken) is null)
        {
            return null;
        }

        item.OrderId = orderId;
        Context.OrderItems.Add(item);
        await Context.SaveChangesAsync(cancellationToken);
        return item;
    }

    /// <inheritdoc/>
    public async Task<OrderItem?> UpdateItemAsync(
        int orderId, int itemId, int quantity, CancellationToken cancellationToken = default)
    {
        var item = await GetItemAsync(orderId, itemId, cancellationToken);
        if (item is null)
        {
            return null;
        }

        item.Quantity = quantity;
        await Context.SaveChangesAsync(cancellationToken);
        return item;
    }

    /// <inheritdoc/>
    public Task DeleteItemAsync(
        int orderId, int itemId, CancellationToken cancellationToken = default)
    {
        var items = Context.OrderItems.Where(item => item.OrderId == orderId && item.Id == itemId);
        return FoodDeliveryDbContext.ExecuteWriteAsync(() => items.ExecuteDeleteAsync(cancellationToken));
    }
}
