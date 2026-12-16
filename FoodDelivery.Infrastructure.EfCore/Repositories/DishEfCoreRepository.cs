using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с блюдами
/// </summary>
public class DishEfCoreRepository(FoodDeliveryDbContext context) : IRepository<Dish, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Dish> Create(Dish entity)
    {
        entity.Id = 0;
        var result = await context.Dishes.AddAsync(entity);
        await context.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Dishes.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Dishes.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<Dish?> Read(int entityId)
    {
        return await context.Dishes
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<Dish>> ReadAll()
    {
        return await context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Restaurant)
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<Dish> Update(Dish entity)
    {
        var existing = await context.Dishes.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {entity.Id} не найдено");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return existing;
    }
}
