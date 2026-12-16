using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с ресторанами
/// </summary>
public class RestaurantEfCoreRepository(FoodDeliveryDbContext context) : IRepository<Restaurant, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Restaurant> Create(Restaurant entity)
    {
        entity.Id = 0;
        var result = await context.Restaurants.AddAsync(entity);
        await context.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Restaurants.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Restaurants.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<Restaurant?> Read(int entityId)
    {
        return await context.Restaurants
            .Include(r => r.Dishes)
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<Restaurant>> ReadAll()
    {
        return await context.Restaurants
            .AsNoTracking()
            .Include(r => r.Dishes)
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<Restaurant> Update(Restaurant entity)
    {
        var existing = await context.Restaurants.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {entity.Id} не найден");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return existing;
    }
}
