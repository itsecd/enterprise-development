using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория категорий изделий с хранением данных в памяти
/// </summary>
public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories = DataSeed.GetCategories();

    /// <inheritdoc />
    public Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Category>>(_categories);

    /// <inheritdoc />
    public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_categories.FirstOrDefault(c => c.Id == id));

    /// <inheritdoc />
    public Task AddAsync(Category entity, CancellationToken ct = default)
    {
        entity.Id = _categories.Count > 0 ? _categories.Max(c => c.Id) + 1 : 1;
        _categories.Add(entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(Category entity, CancellationToken ct = default)
    {
        var index = _categories.FindIndex(c => c.Id == entity.Id);
        if (index != -1) _categories[index] = entity;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = _categories.FirstOrDefault(c => c.Id == id);
        if (entity != null) _categories.Remove(entity);
        return Task.CompletedTask;
    }
}
