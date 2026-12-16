using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для работы с курьерами
/// </summary>
public class CourierEfCoreRepository(FoodDeliveryDbContext context) : IRepository<Courier, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Courier> Create(Courier entity)
    {
        entity.Id = 0;
        var result = await context.Couriers.AddAsync(entity);
        await context.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int entityId)
    {
        var entity = await context.Couriers.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity is null)
        {
            return false;
        }

        context.Couriers.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<Courier?> Read(int entityId)
    {
        return await context.Couriers
            .FirstOrDefaultAsync(e => e.Id == entityId);
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<Courier>> ReadAll()
    {
        return await context.Couriers
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<Courier> Update(Courier entity)
    {
        var existing = await context.Couriers.FirstOrDefaultAsync(e => e.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Курьер с идентификатором {entity.Id} не найден");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return existing;
    }
}
