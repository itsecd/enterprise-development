using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Хранит данные клиентов в памяти.
/// </summary>
/// <param name="seed">Начальные данные клиентов.</param>
public class ClientRepository(DataSeeder seed) : IRepository<Client>
{
    private readonly List<Client> _items = seed.Clients.ToList();

    /// <inheritdoc />
    public IReadOnlyList<Client> GetAll() => _items.ToArray();

    /// <inheritdoc />
    public Client? GetById(int id) => _items.Find(item => item.Id == id);

    /// <inheritdoc />
    public Client Add(Client entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        entity.Id = id;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, Client entity)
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
