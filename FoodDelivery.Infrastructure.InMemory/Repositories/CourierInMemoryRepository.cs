using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий курьеров в оперативной памяти
/// </summary>
public class CourierInMemoryRepository : IRepository<Courier, int>
{
    private readonly List<Courier> _couriers = [.. FoodDeliveryData.Couriers];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<Courier> Create(Courier entity)
    {
        entity.Id = _couriers.Count > 0 ? _couriers.Max(c => c.Id) + 1 : 1;
        _couriers.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<Courier?> Read(int entityId)
    {
        return Task.FromResult(_couriers.FirstOrDefault(c => c.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<Courier>> ReadAll()
    {
        return Task.FromResult<IList<Courier>>([.. _couriers]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<Courier> Update(Courier entity)
    {
        var existing = _couriers.FirstOrDefault(c => c.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Курьер с идентификатором {entity.Id} не найден");

        existing.FullName = entity.FullName;
        existing.PhoneNumber = entity.PhoneNumber;
        existing.Transport = entity.Transport;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _couriers.FirstOrDefault(c => c.Id == entityId);
        return Task.FromResult(existing is not null && _couriers.Remove(existing));
    }
}
