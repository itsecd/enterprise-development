namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Контракт сервиса управления заказами.
/// </summary>
public interface IOrderService : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    /// <summary>
    /// Асинхронно принимает пакет заказов, валидирует каждый заказ и сохраняет корректные записи.
    /// </summary>
    /// <param name="orders">Коллекция входящих заказов.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную обработку пакета заказов.</returns>
    public Task ReceiveOrdersAsync(IList<OrderCreateUpdateDto> orders, CancellationToken ct = default);
}
