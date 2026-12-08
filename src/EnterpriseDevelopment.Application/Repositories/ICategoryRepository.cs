using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Интерфейс репозитория категорий блюд
/// </summary>
public interface ICategoryRepository : IAsyncRepository<DishCategory>
{
}
