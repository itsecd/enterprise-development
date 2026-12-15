using FoodDelivery.Domain;
using FoodDelivery.Infrastructure.InMemory.Data;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий ресторанов.
/// </summary>
public class RestaurantRepository : InMemoryRepositoryBase<Restaurant>
{
    /// <summary>
    /// Инициализирует репозиторий ресторанов начальными данными.
    /// </summary>
    /// <param name="seedData">Набор начальных данных.</param>
    public RestaurantRepository(FoodDeliverySeedData seedData)
        : base(seedData.Restaurants, restaurant => restaurant.Id, (restaurant, id) => restaurant.Id = id)
    {
    }
}
