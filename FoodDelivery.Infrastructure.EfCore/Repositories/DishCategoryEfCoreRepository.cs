using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с категориями блюд
/// </summary>
public class DishCategoryEfCoreRepository(FoodDeliveryDbContext context) : IRepository<DishCategory, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<DishCategory> Create(DishCategory entity)
    {
        entity.Id = 0;
        var result = await context.Categories.AddAsync(entity);
        await context.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Categories.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Categories.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<DishCategory?> Read(int entityId)
    {
        return await context.Categories
            .Include(c => c.Dishes)
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<DishCategory>> ReadAll()
    {
        return await context.Categories
            .AsNoTracking()
            .Include(c => c.Dishes)
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<DishCategory> Update(DishCategory entity)
    {
        var existing = await context.Categories.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Категория блюд с идентификатором {entity.Id} не найдена");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return existing;
    }
}
