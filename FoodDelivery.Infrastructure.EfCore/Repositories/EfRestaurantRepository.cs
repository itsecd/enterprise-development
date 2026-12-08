using FoodDelivery.Domain;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core-репозиторий ресторанов.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class EfRestaurantRepository(FoodDeliveryDbContext context) : EfCoreRepositoryBase<Restaurant>(context)
{
}
