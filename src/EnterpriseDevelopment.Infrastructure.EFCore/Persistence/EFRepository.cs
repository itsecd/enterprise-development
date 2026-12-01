using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Универсальный репозиторий для работы с базой данных
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public class EfRepository<T>(ApplicationDbContext context)
    : IRepository<T>, IAsyncRepository<T> where T : class
{
    protected ApplicationDbContext Context => context;

    private readonly DbSet<T> _entities = context.Set<T>();


    /// <summary>
    /// Получает все сущности
    /// </summary>
    public virtual IEnumerable<T> GetAll()
    {
        return _entities.ToList();
    }

    /// <summary>
    /// Получает сущность по идентификатору
    /// </summary>
    public virtual T? GetById(int id)
    {
        return _entities.Find(id);
    }

    /// <summary>
    /// Добавляет новую сущность
    /// </summary>
    public T Add(T entity)
    {
        _entities.Add(entity);
        context.SaveChanges();

        return entity;
    }

    /// <summary>
    /// Обновляет существующую сущность
    /// </summary>
    public void Update(T entity)
    {
        _entities.Update(entity);
        context.SaveChanges();
    }

    /// <summary>
    /// Удаляет существующую сущность
    /// </summary>
    public void Delete(T entity)
    {
        _entities.Remove(entity);
        context.SaveChanges();
    }

    /// <summary>
    /// Асинхронно получает все сущности
    /// </summary>
    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _entities.ToListAsync();
    }

    /// <summary>
    /// Асинхронно получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _entities.FindAsync(id);
    }

    /// <summary>
    /// Асинхронно добавляет новую сущность
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    public async Task<T> AddAsync(T entity)
    {
        _entities.Add(entity);
        await context.SaveChangesAsync();

        return entity;
    }

    /// <summary>
    /// Асинхронно обновляет существующую сущность
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public async Task UpdateAsync(T entity)
    {
        _entities.Update(entity);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Асинхронно удаляет существующую сущность
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public async Task DeleteAsync(T entity)
    {
        _entities.Remove(entity);
        await context.SaveChangesAsync();
    }
}
