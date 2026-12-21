using DryCleaning.Contracts.Grpc;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис обработки и сохранения потока импортируемых контрактов химчистки</summary>
public interface IIngestionService
{
    /// <summary>Обрабатывает поток сообщений и сохраняет сущности в хранилище</summary>
    /// <param name="messages">Асинхронный поток сообщений</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сводка по количеству сохранённых записей</returns>
    public Task<IngestionSummary> ProcessStreamAsync(
    IAsyncEnumerable<IngestionMessage> messages,
    CancellationToken cancellationToken = default);
}