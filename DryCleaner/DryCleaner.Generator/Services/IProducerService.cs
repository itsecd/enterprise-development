using DryCleaner.Application.Contracts.Order;

namespace DryCleaner.Generator.Services;

/// <summary>
/// Определяет контракт для отправки сгенерированных заказов.
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет пакет заказов через брокер сообщений.
    /// </summary>
    /// <param name="batch">Пакет заказов.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача отправки пакета заказов.</returns>
    public Task SendAsync(IList<OrderCreateUpdateDto> batch, CancellationToken cancellationToken);
}