using FitnessClub.Contracts.Messaging;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>
/// Обработчик событий изменения сущностей
/// </summary>
/// <typeparam name="TDto">Тип DTO, связанный со событием изменения сущности</typeparam>
public interface IEntityEventHandler<TDto>
{
    /// <summary>
    /// Обрабатывает событие изменения сущности
    /// </summary>
    /// <param name="entityChangedEvent">Событие изменения сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Таска, представляющая асинхронную операцию</returns>
    public Task HandleAsync(
        EntityChangedEvent<TDto> entityChangedEvent,
        CancellationToken cancellationToken = default);
}
