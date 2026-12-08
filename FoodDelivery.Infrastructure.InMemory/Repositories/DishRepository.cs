using FoodDelivery.Domain;
using FoodDelivery.Infrastructure.InMemory.Data;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий блюд.
/// </summary>
public class DishRepository : InMemoryRepositoryBase<Dish>
{
    /// <summary>
    /// Инициализирует репозиторий блюд начальными данными.
    /// </summary>
    /// <param name="seedData">Набор начальных данных.</param>
    public DishRepository(FoodDeliverySeedData seedData)
        : base(seedData.Dishes, dish => dish.Id, (dish, id) => dish.Id = id)
    {
    }
}
