using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий категорий блюд в оперативной памяти
/// </summary>
public class DishCategoryInMemoryRepository : IRepository<DishCategory, int>
{
    private readonly List<DishCategory> _categories = [.. FoodDeliveryData.Categories];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<DishCategory> Create(DishCategory entity)
    {
        entity.Id = _categories.Count > 0 ? _categories.Max(c => c.Id) + 1 : 1;
        _categories.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<DishCategory?> Read(int entityId)
    {
        return Task.FromResult(_categories.FirstOrDefault(c => c.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<DishCategory>> ReadAll()
    {
        return Task.FromResult<IList<DishCategory>>([.. _categories]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<DishCategory> Update(DishCategory entity)
    {
        var existing = _categories.FirstOrDefault(c => c.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Категория блюд с идентификатором {entity.Id} не найдена");

        existing.Name = entity.Name;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _categories.FirstOrDefault(c => c.Id == entityId);
        return Task.FromResult(existing is not null && _categories.Remove(existing));
    }
}
