using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория категорий изделий с хранением данных в памяти
/// </summary>
public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories = DataSeed.GetCategories();

    public IEnumerable<Category> GetAll() => _categories;

    public Category? GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

    public void Add(Category entity)
    {
        entity.Id = _categories.Any() ? _categories.Max(c => c.Id) + 1 : 1;
        _categories.Add(entity);
    }

    public void Update(Category entity)
    {
        var index = _categories.FindIndex(c => c.Id == entity.Id);
        if (index != -1) _categories[index] = entity;
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null) _categories.Remove(entity);
    }
}

