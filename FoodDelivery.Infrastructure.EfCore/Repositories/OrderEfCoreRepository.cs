using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с заказами
/// </summary>
public class OrderEfCoreRepository(FoodDeliveryDbContext context) : IRepository<Order, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Order> Create(Order entity)
    {
        entity.Id = 0;
        var result = await context.Orders.AddAsync(entity);
        await context.SaveChangesAsync();
        return (await Read(result.Entity.Id))!;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Orders.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Orders.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<Order?> Read(int entityId)
    {
        return await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.Courier)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<Order>> ReadAll()
    {
        return await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.Courier)
            .Include(o => o.Items)
                .ThenInclude(i => i.Dish)
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<Order> Update(Order entity)
    {
        var existing = await context.Orders.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {entity.Id} не найден");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return (await Read(entity.Id))!;
    }
}
