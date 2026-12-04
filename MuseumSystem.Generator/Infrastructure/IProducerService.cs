using MuseumSystem.Contracts.Models;

namespace MuseumSystem.Generator.Infrastructure;

/// <summary>
/// Отправка пачек контрактов во внешнюю шину сообщений
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет пачку контрактов билетов в шину
    /// </summary>
    /// <param name="batch">Пачка контрактов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task SendAsync(IList<TicketCreateRequest> batch, CancellationToken cancellationToken);
}
