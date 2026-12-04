using MuseumSystem.Contracts.Models;

namespace MuseumSystem.Contracts.Interfaces;

/// <summary>
/// Прием пакетов контрактов билетов из шины сообщений
/// Невалид контракты не прерывают обработку,попадают в список отсева
/// </summary>
public interface ITicketBatchReceiver
{
    /// <summary>
    /// Принимает пакет контрактов и сохраняет валидные билеты
    /// </summary>
    /// <param name="batch">Коллекция контрактов билетов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Количество сохраненных билетов и список отсеянных</returns>
    public Task<BatchReceiveResult> ReceiveBatchAsync(
        IList<TicketCreateRequest> batch,
        CancellationToken cancellationToken);
}
