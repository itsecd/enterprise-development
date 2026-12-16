using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий клиентов в оперативной памяти
/// </summary>
public class CustomerInMemoryRepository : IRepository<Customer, int>
{
    private readonly List<Customer> _customers = [.. FoodDeliveryData.Customers];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<Customer> Create(Customer entity)
    {
        entity.Id = _customers.Count > 0 ? _customers.Max(c => c.Id) + 1 : 1;
        _customers.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<Customer?> Read(int entityId)
    {
        return Task.FromResult(_customers.FirstOrDefault(c => c.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<Customer>> ReadAll()
    {
        return Task.FromResult<IList<Customer>>([.. _customers]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<Customer> Update(Customer entity)
    {
        var existing = _customers.FirstOrDefault(c => c.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {entity.Id} не найден");

        existing.FullName = entity.FullName;
        existing.PhoneNumber = entity.PhoneNumber;
        existing.Address = entity.Address;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _customers.FirstOrDefault(c => c.Id == entityId);
        return Task.FromResult(existing is not null && _customers.Remove(existing));
    }
}
