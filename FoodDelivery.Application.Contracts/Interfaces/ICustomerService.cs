using FoodDelivery.Application.Contracts.Dto;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для работы с клиентами
/// </summary>
public interface ICustomerService : IApplicationService<CustomerDto, CustomerCreateUpdateDto, int>
{
    /// <summary>
    /// Получить историю заказов указанного клиента
    /// </summary>
    public Task<IList<OrderDto>> GetOrders(int customerId);
}
