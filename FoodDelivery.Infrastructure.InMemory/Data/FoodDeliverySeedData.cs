using FoodDelivery.Domain;
using FoodDelivery.Domain.Data;

namespace FoodDelivery.Infrastructure.InMemory.Data;

/// <summary>
/// Начальные тестовые данные службы доставки еды для in-memory хранилища.
/// </summary>
public class FoodDeliverySeedData
{
    /// <summary>
    /// Начальный список категорий блюд.
    /// </summary>
    public List<Category> Categories { get; }

    /// <summary>
    /// Начальный список блюд.
    /// </summary>
    public List<Dish> Dishes { get; }

    /// <summary>
    /// Начальный список ресторанов.
    /// </summary>
    public List<Restaurant> Restaurants { get; }

    /// <summary>
    /// Начальный список клиентов.
    /// </summary>
    public List<Client> Clients { get; }

    /// <summary>
    /// Начальный список заказов.
    /// </summary>
    public List<Order> Orders { get; }

    /// <summary>
    /// Инициализирует согласованный набор тестовых данных из <see cref="DataSeeder"/>.
    /// </summary>
    public FoodDeliverySeedData()
    {
        Categories = DataSeeder.GetCategories();
        Dishes = DataSeeder.GetDishes(Categories);
        Restaurants = DataSeeder.GetRestaurants();
        Clients = DataSeeder.GetClients();
        Orders = DataSeeder.GetOrders(Clients, Restaurants, Dishes);
    }
}
