using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Универсальный репозиторий для работы с базой данных
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public class EfRepository<T>(ApplicationDbContext context)
    : IAsyncRepository<T> where T : class
{
    protected ApplicationDbContext Context => context;

    private readonly DbSet<T> _entities = context.Set<T>();

    /// <summary>
    /// Асинхронно получает все сущности
    /// </summary>
    public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _entities.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Асинхронно получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _entities.FindAsync([id], cancellationToken);
    }

    /// <summary>
    /// Асинхронно добавляет новую сущность
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        _entities.Add(entity);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    /// <summary>
    /// Асинхронно обновляет существующую сущность
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _entities.Update(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Асинхронно удаляет существующую сущность
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _entities.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
