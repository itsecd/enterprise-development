using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Интерфейс репозитория блюд
/// </summary>
public interface IDishRepository : IAsyncRepository<Dish>
{
}
