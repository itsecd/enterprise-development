using FoodDelivery.Application.Contracts.DTOs;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Прикладной сервис для работы с заказами
/// </summary>
public interface IOrderService
    : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    /// <summary>
    /// Сохраняет сгенерированный заказ вместе с его позициями
    /// </summary>
    /// <param name="dto">Сгенерированный заказ</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Сохранённый заказ с назначенным идентификатором</returns>
    Task<OrderDto> CreateGeneratedAsync(
        GeneratedOrderDto dto,
        CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает список заказов, которые ещё не были доставлены
    /// </summary>
    Task<IList<OrderDto>> GetNotDeliveredAsync();
}