using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core-репозиторий заказов.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class EfOrderRepository(FoodDeliveryDbContext context) : EfCoreRepositoryBase<Order>(context), IOrderRepository
{
    /// <inheritdoc />
    public override async Task<IReadOnlyList<Order>> GetAllAsync()
    {
        return await DbSet
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .Include(order => order.Items)
            .ThenInclude(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .OrderBy(order => order.Id)
            .ToListAsync();
    }

    /// <inheritdoc />
    public override async Task<Order?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .Include(order => order.Items)
            .ThenInclude(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .FirstOrDefaultAsync(order => order.Id == id);
    }

    /// <inheritdoc />
    public override async Task<Order> AddAsync(Order entity)
    {
        var client = await Context.Clients.FindAsync(entity.ClientId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {entity.ClientId} не найден.");

        var restaurant = await Context.Restaurants.FindAsync(entity.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {entity.RestaurantId} не найден.");

        var resolvedItems = await ResolveItemsAsync(entity.Items);

        entity.Client = client;
        entity.Restaurant = restaurant;
        entity.Items = resolvedItems;

        await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    /// <inheritdoc />
    public override async Task<Order> UpdateAsync(int id, Order entity)
    {
        var existing = await DbSet
            .Include(order => order.Client)
            .Include(order => order.Restaurant)
            .Include(order => order.Items)
            .ThenInclude(item => item.Dish)
            .ThenInclude(dish => dish.Category)
            .FirstOrDefaultAsync(order => order.Id == id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        var client = await Context.Clients.FindAsync(entity.ClientId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {entity.ClientId} не найден.");

        var restaurant = await Context.Restaurants.FindAsync(entity.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {entity.RestaurantId} не найден.");

        var resolvedItems = await ResolveItemsAsync(entity.Items);

        Context.Entry(existing).CurrentValues.SetValues(entity);
        existing.Id = id;
        existing.Client = client;
        existing.Restaurant = restaurant;

        Context.OrderItems.RemoveRange(existing.Items);
        existing.Items.Clear();
        foreach (var item in resolvedItems)
        {
            item.OrderId = id;
            existing.Items.Add(item);
        }

        await Context.SaveChangesAsync();
        return existing;
    }

    private async Task<List<OrderItem>> ResolveItemsAsync(IEnumerable<OrderItem> sourceItems)
    {
        var resolved = new List<OrderItem>();
        foreach (var item in sourceItems)
        {
            var dish = await Context.Dishes
                .Include(d => d.Category)
                .FirstOrDefaultAsync(d => d.Id == item.DishId)
                ?? throw new KeyNotFoundException($"Блюдо с идентификатором {item.DishId} не найдено.");

            resolved.Add(new OrderItem
            {
                DishId = dish.Id,
                Dish = dish,
                Quantity = item.Quantity
            });
        }

        return resolved;
    }
}
