using FitnessClub.Contracts.Messaging;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>
/// Публикует события изменения сущностей
/// </summary>
public interface IEntityEventPublisher<TDto>
{
    /// <summary>
    /// Отправляет событие в брокер сообщений
    /// </summary>
    /// <param name="entityChangedEvent">Событие изменения сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Таска, представляющая асинхронную операцию</returns>
    public Task PublishAsync(
        EntityChangedEvent<TDto> entityChangedEvent,
        CancellationToken cancellationToken = default);
}
