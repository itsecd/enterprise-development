using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий ресторанов в оперативной памяти
/// </summary>
public class RestaurantInMemoryRepository : IRepository<Restaurant, int>
{
    private readonly List<Restaurant> _restaurants = [.. FoodDeliveryData.Restaurants];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<Restaurant> Create(Restaurant entity)
    {
        entity.Id = _restaurants.Count > 0 ? _restaurants.Max(r => r.Id) + 1 : 1;
        _restaurants.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<Restaurant?> Read(int entityId)
    {
        return Task.FromResult(_restaurants.FirstOrDefault(r => r.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<Restaurant>> ReadAll()
    {
        return Task.FromResult<IList<Restaurant>>([.. _restaurants]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<Restaurant> Update(Restaurant entity)
    {
        var existing = _restaurants.FirstOrDefault(r => r.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {entity.Id} не найден");

        existing.Name = entity.Name;
        existing.Address = entity.Address;
        existing.Rating = entity.Rating;
        existing.WorkingHours = entity.WorkingHours;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _restaurants.FirstOrDefault(r => r.Id == entityId);
        return Task.FromResult(existing is not null && _restaurants.Remove(existing));
    }
}
