using AutoService.Contracts.Dto;

namespace AutoService.Generator.Messaging;

/// <summary>
/// Отправка заказов серверу через брокер сообщений
/// </summary>
public interface IOrderPublisher
{
    /// <summary>
    /// Создаёт поток для заказов, если его ещё нет
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task EnsureStreamAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Отправляет заказ и ждёт подтверждения от брокера. Если брокер недоступен, повторяет попытки
    /// </summary>
    /// <param name="order">Заказ</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task PublishAsync(OrderEditDto order, CancellationToken cancellationToken);
}
