using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Базовая реализация репозитория на основе EF Core
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public abstract class EfRepository<T>(FitnessGymDbContext context) : IRepository<T>
    where T : class
{
    /// <summary>
    /// Запрос к набору сущностей, который наследники могут дополнить
    /// </summary>
    protected virtual IQueryable<T> Query() => context.Set<T>();

    /// <summary>
    /// Получить список всех сущностей
    /// </summary>
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await Query().ToListAsync();
    }

    /// <summary>
    /// Получить сущность по идентификатору
    /// </summary>
    public async Task<T?> GetByIdAsync(int id)
    {
        return await Query().FirstOrDefaultAsync(entity => EF.Property<int>(entity, "Id") == id);
    }

    /// <summary>
    /// Добавить новую сущность
    /// </summary>
    public async Task<T> AddAsync(T entity)
    {
        await context.Set<T>().AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Добавить несколько сущностей за одно сохранение
    /// </summary>
    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await context.Set<T>().AddRangeAsync(entities);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные сущности
    /// </summary>
    public async Task<bool> UpdateAsync(T entity)
    {
        context.Set<T>().Update(entity);
        var affectedRows = await context.SaveChangesAsync();
        return affectedRows > 0;
    }

    /// <summary>
    /// Удалить сущность
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null) return false;

        context.Set<T>().Remove(entity);
        var affectedRows = await context.SaveChangesAsync();
        return affectedRows > 0;
    }
}
