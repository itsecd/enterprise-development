using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Generator.Messaging;

/// <summary>
/// Интерфейс отправителя контрактов заказов
/// </summary>
public interface IOrderProducer
{
    /// <summary>
    /// Отправляет пачку заказов
    /// </summary>
    public Task SendAsync(
        IReadOnlyList<CreateOrderDto> orders,
        CancellationToken cancellationToken);
}