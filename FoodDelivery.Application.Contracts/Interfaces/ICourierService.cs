using FoodDelivery.Application.Contracts.Dto;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для работы с курьерами
/// </summary>
public interface ICourierService : IApplicationService<CourierDto, CourierCreateUpdateDto, int>
{
    /// <summary>
    /// Получить список заказов, назначенных указанному курьеру
    /// </summary>
    public Task<IList<OrderDto>> GetOrders(int courierId);
}
