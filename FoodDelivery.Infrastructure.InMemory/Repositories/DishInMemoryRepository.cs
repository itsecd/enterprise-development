using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий блюд в оперативной памяти
/// </summary>
public class DishInMemoryRepository : IRepository<Dish, int>
{
    private readonly List<Dish> _dishes = [.. FoodDeliveryData.Dishes];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<Dish> Create(Dish entity)
    {
        entity.Id = _dishes.Count > 0 ? _dishes.Max(d => d.Id) + 1 : 1;
        _dishes.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<Dish?> Read(int entityId)
    {
        return Task.FromResult(_dishes.FirstOrDefault(d => d.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<Dish>> ReadAll()
    {
        return Task.FromResult<IList<Dish>>([.. _dishes]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<Dish> Update(Dish entity)
    {
        var existing = _dishes.FirstOrDefault(d => d.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {entity.Id} не найдено");

        existing.Name = entity.Name;
        existing.Weight = entity.Weight;
        existing.Price = entity.Price;
        existing.CategoryId = entity.CategoryId;
        existing.RestaurantId = entity.RestaurantId;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _dishes.FirstOrDefault(d => d.Id == entityId);
        return Task.FromResult(existing is not null && _dishes.Remove(existing));
    }
}
