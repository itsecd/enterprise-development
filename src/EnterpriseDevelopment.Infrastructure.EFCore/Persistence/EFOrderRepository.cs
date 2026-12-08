using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Репозиторий заказов на основе Entity Framework Core
/// </summary>
public class EfOrderRepository(ApplicationDbContext context)
    : IOrderRepository
{
    /// <summary>
    /// Асинхронно получает все заказы вместе со связанными данными
    /// </summary>
    /// <returns>Коллекция заказов</returns>
    public async Task<List<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await context.Orders
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .ToListAsync(cancellationToken);

        var items = await context.OrderItems
            .Include(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .ToListAsync(cancellationToken);

        foreach (var order in orders)
        {
            order.Dishes = items
                .Where(item => item.OrderId == order.Id)
                .SelectMany(item =>
                    Enumerable.Repeat(item.Dish, item.Quantity))
                .ToList();
        }

        return orders;
    }

    /// <summary>
    /// Асинхронно получает заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Найденный заказ или null</returns>
    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await context.Orders
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        var items = await context.OrderItems
            .Where(item => item.OrderId == id)
            .Include(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .ToListAsync(cancellationToken);

        order.Dishes = items
            .SelectMany(item =>
                Enumerable.Repeat(item.Dish, item.Quantity))
            .ToList();

        return order;
    }

    /// <summary>
    /// Асинхронно добавляет заказ с позициями блюд
    /// </summary>
    /// <param name="order">Добавляемый заказ</param>
    /// <returns>Созданный заказ</returns>
    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        var items = order.Dishes
            .GroupBy(dish => dish.Id)
            .Select(group => new OrderItem
            {
                Order = order,
                DishId = group.Key,
                Quantity = group.Count()
            })
            .ToList();

        context.Orders.Add(order);
        context.OrderItems.AddRange(items);

        await context.SaveChangesAsync(cancellationToken);

        return order;
    }

    /// <summary>
    /// Асинхронно обновляет заказ и количество блюд
    /// </summary>
    /// <param name="order">Обновляемый заказ</param>
    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        var quantities = order.Dishes
            .GroupBy(dish => dish.Id)
            .ToDictionary(
                group => group.Key,
                group => group.Count());

        var existingItems = await context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToListAsync(cancellationToken);

        foreach (var item in existingItems)
        {
            if (quantities.TryGetValue(item.DishId, out var quantity))
            {
                item.Quantity = quantity;
                quantities.Remove(item.DishId);
            }
            else
            {
                context.OrderItems.Remove(item);
            }
        }

        foreach (var pair in quantities)
        {
            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                DishId = pair.Key,
                Quantity = pair.Value
            });
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Асинхронно удаляет заказ и связанные позиции
    /// </summary>
    /// <param name="order">Удаляемый заказ</param>
    public async Task DeleteAsync(Order order, CancellationToken cancellationToken = default)
    {
        var items = await context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToListAsync(cancellationToken);

        context.OrderItems.RemoveRange(items);
        context.Orders.Remove(order);

        await context.SaveChangesAsync(cancellationToken);
    }
}
