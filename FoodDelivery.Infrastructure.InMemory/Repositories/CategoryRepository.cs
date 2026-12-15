using FoodDelivery.Domain;
using FoodDelivery.Infrastructure.InMemory.Data;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий категорий блюд.
/// </summary>
public class CategoryRepository : InMemoryRepositoryBase<Category>
{
    /// <summary>
    /// Инициализирует репозиторий категорий начальными данными.
    /// </summary>
    /// <param name="seedData">Набор начальных данных.</param>
    public CategoryRepository(FoodDeliverySeedData seedData)
        : base(seedData.Categories, category => category.Id, (category, id) => category.Id = id)
    {
    }
}
