using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с позициями заказов
/// </summary>
public class OrderItemEfCoreRepository(FoodDeliveryDbContext context) : IRepository<OrderItem, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<OrderItem> Create(OrderItem entity)
    {
        entity.Id = 0;
        var result = await context.OrderItems.AddAsync(entity);
        await context.SaveChangesAsync();
        return (await Read(result.Entity.Id))!;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.OrderItems.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.OrderItems.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<OrderItem?> Read(int entityId)
    {
        return await context.OrderItems
            .Include(i => i.Order)
            .Include(i => i.Dish)
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<OrderItem>> ReadAll()
    {
        return await context.OrderItems
            .AsNoTracking()
            .Include(i => i.Order)
            .Include(i => i.Dish)
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<OrderItem> Update(OrderItem entity)
    {
        var existing = await context.OrderItems.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Позиция заказа с идентификатором {entity.Id} не найдена");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return (await Read(entity.Id))!;
    }
}
