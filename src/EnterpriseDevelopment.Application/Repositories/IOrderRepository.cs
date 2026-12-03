using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Интерфейс репозитория заказов
/// </summary>
public interface IOrderRepository : IAsyncRepository<Order>
{
}
