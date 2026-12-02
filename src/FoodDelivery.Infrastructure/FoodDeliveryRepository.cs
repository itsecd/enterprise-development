using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>Хранение сущностей в памяти.</summary>
public class FoodDeliveryRepository : IFoodDeliveryRepository
{
    /// <summary>Объект для согласованного доступа к данным.</summary>
    public object SyncRoot { get; } = new();
    /// <summary>Клиенты.</summary>
    public IRepository<Client> Clients { get; }
    /// <summary>Рестораны.</summary>
    public IRepository<Restaurant> Restaurants { get; }
    /// <summary>Категории.</summary>
    public IRepository<DishCategory> Categories { get; }
    /// <summary>Блюда.</summary>
    public IRepository<Dish> Dishes { get; }
    /// <summary>Заказы.</summary>
    public IRepository<Order> Orders { get; }
    /// <summary>Позиции заказов.</summary>
    public IRepository<OrderItem> OrderItems { get; }

    /// <summary>Создаёт репозитории и заполняет их начальными данными.</summary>
    public FoodDeliveryRepository()
    {
        var seed = new DataSeeder();
        Clients = new InMemoryRepository<Client>(seed.Clients, x => x.Id, (x, id) => x.Id = id);
        Restaurants = new InMemoryRepository<Restaurant>(seed.Restaurants, x => x.Id, (x, id) => x.Id = id);
        Categories = new InMemoryRepository<DishCategory>(seed.DishCategories, x => x.Id, (x, id) => x.Id = id);
        Dishes = new InMemoryRepository<Dish>(seed.Dishes, x => x.Id, (x, id) => x.Id = id);
        Orders = new InMemoryRepository<Order>(seed.Orders, x => x.Id, (x, id) => x.Id = id);
        OrderItems = new InMemoryRepository<OrderItem>(seed.OrderItems, x => x.Id, (x, id) => x.Id = id);
    }
}

internal class InMemoryRepository<T>(IEnumerable<T> initialData, Func<T, int> getId, Action<T, int> setId) : IRepository<T> where T : class
{
    private readonly List<T> _items = initialData.ToList();
    public IReadOnlyList<T> GetAll() => _items.ToArray();
    public T? GetById(int id) => _items.Find(item => getId(item) == id);

    public T Add(T entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(getId) + 1;
        setId(entity, id);
        _items.Add(entity);
        return entity;
    }

    public bool Update(int id, T entity)
    {
        var index = _items.FindIndex(item => getId(item) == id);
        if (index < 0) return false;
        setId(entity, id);
        _items[index] = entity;
        return true;
    }

    public bool Delete(int id)
    {
        var index = _items.FindIndex(item => getId(item) == id);
        if (index < 0) return false;
        _items.RemoveAt(index);
        return true;
    }
}
