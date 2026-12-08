namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Контракт сервиса управления заказами.
/// </summary>
public interface IOrderService : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
}
