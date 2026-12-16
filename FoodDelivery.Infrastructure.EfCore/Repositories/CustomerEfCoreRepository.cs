using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с клиентами
/// </summary>
public class CustomerEfCoreRepository(FoodDeliveryDbContext context) : IRepository<Customer, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Customer> Create(Customer entity)
    {
        entity.Id = 0;
        var result = await context.Customers.AddAsync(entity);
        await context.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Customers.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Customers.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<Customer?> Read(int entityId)
    {
        return await context.Customers
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<Customer>> ReadAll()
    {
        return await context.Customers
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<Customer> Update(Customer entity)
    {
        var existing = await context.Customers.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {entity.Id} не найден");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return existing;
    }
}
