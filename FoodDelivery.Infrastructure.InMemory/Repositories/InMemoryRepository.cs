using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Асинхронная реализация обобщённого репозитория для хранения доменных сущностей в оперативной памяти.
/// </summary>
public class InMemoryRepository<TEntity>(List<TEntity> items) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<TEntity>>(items);

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(items.FirstOrDefault(x => x.Id == id));

    public Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        entity.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
        items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var existing = items.FirstOrDefault(x => x.Id == entity.Id);
        if (existing is null) return Task.FromResult(false);

        var index = items.IndexOf(existing);
        items[index] = entity;
        return Task.FromResult(true);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = items.FirstOrDefault(x => x.Id == id);
        if (existing is not null)
        {
            items.Remove(existing);
        }

        return Task.CompletedTask;
    }
}