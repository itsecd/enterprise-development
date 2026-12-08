using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Хранит данные категорий блюд в памяти.
/// </summary>
/// <param name="seed">Начальные данные категорий блюд.</param>
public class CategoryRepository(DataSeeder seed) : IRepository<DishCategory>
{
    private readonly List<DishCategory> _items = seed.DishCategories.ToList();

    /// <inheritdoc />
    public IReadOnlyList<DishCategory> GetAll() => _items.ToArray();

    /// <inheritdoc />
    public DishCategory? GetById(int id) => _items.Find(item => item.Id == id);

    /// <inheritdoc />
    public DishCategory Add(DishCategory entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        entity.Id = id;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, DishCategory entity)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        entity.Id = id;
        _items[index] = entity;
        return true;
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }
}
