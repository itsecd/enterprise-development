using FoodDelivery.Application.Contracts.DTOs;

namespace FoodDelivery.Generator;

/// <summary>
/// Определяет отправку сгенерированных заказов
/// </summary>
public interface IOrderPublisher
{
    /// <summary>
    /// Публикует партию сгенерированных заказов
    /// </summary>
    /// <param name="orders">Заказы для отправки</param>
    /// <param name="cancellationToken">Токен отмены публикации</param>
    /// <returns>Задача, представляющая публикацию партии</returns>
    Task PublishAsync(
        IReadOnlyList<GeneratedOrderDto> orders,
        CancellationToken cancellationToken);
}