using FoodDelivery.Domain;
using FoodDelivery.Infrastructure.InMemory.Data;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий клиентов.
/// </summary>
public class ClientRepository : InMemoryRepositoryBase<Client>
{
    /// <summary>
    /// Инициализирует репозиторий клиентов начальными данными.
    /// </summary>
    /// <param name="seedData">Набор начальных данных.</param>
    public ClientRepository(FoodDeliverySeedData seedData)
        : base(seedData.Clients, client => client.Id, (client, id) => client.Id = id)
    {
    }
}
