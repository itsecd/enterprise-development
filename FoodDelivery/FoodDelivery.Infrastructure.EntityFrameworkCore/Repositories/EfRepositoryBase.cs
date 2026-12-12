using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Базовый репозиторий для хранения сущностей в базе данных
/// </summary>
/// <typeparam name="T">Тип доменной сущности</typeparam>
/// <param name="context">Контекст базы данных</param>
/// <param name="getId">Функция получения идентификатора сущности</param>
public abstract class EfRepositoryBase<T>(
    FoodDeliveryDbContext context,
    Func<T, int> getId) where T : class
{
    /// <summary>
    /// Набор хранимых сущностей
    /// </summary>
    protected DbSet<T> Items => context.Set<T>();

    /// <summary>
    /// Формирует запрос для получения сущностей
    /// </summary>
    /// <returns>Запрос к таблице базы данных</returns>
    protected virtual IQueryable<T> GetQuery() => Items;

    /// <summary>
    /// Возвращает все сущности из базы данных
    /// </summary>
    /// <returns>Список всех сущностей</returns>
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await GetQuery()
            .AsNoTracking()
            .OrderBy(x => EF.Property<int>(x, "Id"))
            .ToListAsync();
    }

    /// <summary>
    /// Находит сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность</returns>
    public async Task<T?> GetByIdAsync(int id)
    {
        return await GetQuery()
            .FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id);
    }

    /// <summary>
    /// Добавляет сущность в базу данных
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    public async Task AddAsync(T entity)
    {
        await Items.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновляет данные существующей сущности
    /// </summary>
    /// <param name="entity">Сущность с обновлёнными значениями</param>
    public async Task UpdateAsync(T entity)
    {
        var existing = await Items.FindAsync(getId(entity));
        if (existing is null) return;

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удаляет сущность из базы данных по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    public async Task DeleteAsync(int id)
    {
        var existing = await Items.FindAsync(id);
        if (existing is null) return;

        Items.Remove(existing);
        await context.SaveChangesAsync();
    }
}