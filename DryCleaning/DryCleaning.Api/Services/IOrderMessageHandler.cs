using DryCleaning.Contracts.Dtos;

namespace DryCleaning.Api.Services;

/// <summary>
/// Обработчик входящих сообщений о новых заказах
/// </summary>
public interface IOrderMessageHandler
{
    /// <summary>
    /// Обрабатывает входящее сообщение о новом заказе и сохраняет его в систему
    /// </summary>
    /// <param name="dto">Данные заказа из брокера сообщений</param>
    /// <param name="ct">Токен отмены операции</param>
    public Task HandleAsync(OrderMessageDto dto, CancellationToken ct = default);
}
