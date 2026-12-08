using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Хранит данные ресторанов в памяти.
/// </summary>
/// <param name="seed">Начальные данные ресторанов.</param>
public class RestaurantRepository(DataSeeder seed) : IRepository<Restaurant>
{
    private readonly List<Restaurant> _items = seed.Restaurants.ToList();

    /// <inheritdoc />
    public IReadOnlyList<Restaurant> GetAll() => _items.ToArray();

    /// <inheritdoc />
    public Restaurant? GetById(int id) => _items.Find(item => item.Id == id);

    /// <inheritdoc />
    public Restaurant Add(Restaurant entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        entity.Id = id;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, Restaurant entity)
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
