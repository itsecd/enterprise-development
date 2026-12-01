using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Репозиторий заказов на основе Entity Framework Core
/// </summary>
public class EfOrderRepository(ApplicationDbContext context)
    : IOrderRepository, IAsyncRepository<Order>
{
    /// <summary>
    /// Получает все заказы вместе с блюдами
    /// </summary>
    public IEnumerable<Order> GetAll()
    {
        var orders = context.Orders.ToList();

        var items = context.OrderItems
            .Include(item => item.Dish)
            .ToList();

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
    /// Получает заказ по идентификатору
    /// </summary>
    public Order? GetById(int id)
    {
        var order = context.Orders.Find(id);

        if (order is null)
        {
            return null;
        }

        order.Dishes = context.OrderItems
            .Where(item => item.OrderId == id)
            .Include(item => item.Dish)
            .AsEnumerable()
            .SelectMany(item =>
                Enumerable.Repeat(item.Dish, item.Quantity))
            .ToList();

        return order;
    }

    /// <summary>
    /// Добавляет заказ с позициями блюд
    /// </summary>
    public Order Add(Order order)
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

        context.SaveChanges();

        return order;
    }

    /// <summary>
    /// Обновляет заказ и количество блюд
    /// </summary>
    public void Update(Order order)
    {
        var quantities = order.Dishes
            .GroupBy(dish => dish.Id)
            .ToDictionary(
                group => group.Key,
                group => group.Count());

        var existingItems = context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToList();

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

        context.SaveChanges();
    }

    /// <summary>
    /// Удаляет заказ и связанные позиции
    /// </summary>
    public void Delete(Order order)
    {
        var items = context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToList();

        context.OrderItems.RemoveRange(items);
        context.Orders.Remove(order);

        context.SaveChanges();
    }

    /// <summary>
    /// Асинхронно получает все заказы вместе со связанными данными
    /// </summary>
    /// <returns>Коллекция заказов</returns>
    public async Task<List<Order>> GetAllAsync()
    {
        var orders = await context.Orders
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .ToListAsync();

        var items = await context.OrderItems
            .Include(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .ToListAsync();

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
    public async Task<Order?> GetByIdAsync(int id)
    {
        var order = await context.Orders
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
        {
            return null;
        }

        var items = await context.OrderItems
            .Where(item => item.OrderId == id)
            .Include(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .ToListAsync();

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
    public async Task<Order> AddAsync(Order order)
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

        await context.SaveChangesAsync();

        return order;
    }

    /// <summary>
    /// Асинхронно обновляет заказ и количество блюд
    /// </summary>
    /// <param name="order">Обновляемый заказ</param>
    public async Task UpdateAsync(Order order)
    {
        var quantities = order.Dishes
            .GroupBy(dish => dish.Id)
            .ToDictionary(
                group => group.Key,
                group => group.Count());

        var existingItems = await context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToListAsync();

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

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Асинхронно удаляет заказ и связанные позиции
    /// </summary>
    /// <param name="order">Удаляемый заказ</param>
    public async Task DeleteAsync(Order order)
    {
        var items = await context.OrderItems
            .Where(item => item.OrderId == order.Id)
            .ToListAsync();

        context.OrderItems.RemoveRange(items);
        context.Orders.Remove(order);

        await context.SaveChangesAsync();
    }
}
