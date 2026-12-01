using FoodDelivery.Contracts.Dtos.Orders;

namespace FoodDelivery.Application.Interfaces.Services;

/// <summary>
/// Приём пакетов контрактов заказов из шины сообщений.
/// Невалидные заказы пропускаются.
/// </summary>
public interface IOrderBatchReceiver
{
    /// <summary>
    /// Принимает пакет контрактов и сохраняет валидные заказы.
    /// </summary>
    public Task<BatchReceiveResult> ReceiveBatch(IList<OrderCreateUpdateDto> batch, CancellationToken cancellationToken);
}