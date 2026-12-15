using FoodDelivery.Domain;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core-репозиторий клиентов.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class EfClientRepository(FoodDeliveryDbContext context) : EfCoreRepositoryBase<Client>(context)
{
}
