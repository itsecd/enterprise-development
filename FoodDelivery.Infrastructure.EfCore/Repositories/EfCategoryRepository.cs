using FoodDelivery.Domain;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core-репозиторий категорий блюд.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class EfCategoryRepository(FoodDeliveryDbContext context) : EfCoreRepositoryBase<Category>(context)
{
}
