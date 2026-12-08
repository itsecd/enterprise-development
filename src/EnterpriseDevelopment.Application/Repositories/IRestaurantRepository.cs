using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Интерфейс репозитория ресторанов
/// </summary>
public interface IRestaurantRepository : IAsyncRepository<Restaurant>
{
}
