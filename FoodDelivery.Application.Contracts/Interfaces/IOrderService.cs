using FoodDelivery.Application.Contracts.Dto;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для работы с заказами
/// </summary>
public interface IOrderService : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    /// <summary>
    /// Получить список позиций указанного заказа
    /// </summary>
    public Task<IList<OrderItemDto>> GetOrderItems(int orderId);

    /// <summary>
    /// Пакетное создание списка заказов
    /// </summary>
    public Task<IList<OrderDto>> CreateBatch(IList<OrderCreateUpdateDto> dtos);
}
