namespace FitnessClub.Contracts.Messaging;

/// <summary>
/// Событие создания, изменения или удаления сущности
/// </summary>
/// <param name="EventType">Тип операции</param>
/// <param name="EntityId">Айди сущности</param>
/// <param name="Payload">Состояние сущности, если есть</param>
/// <param name="OccurredAt">Время формирования события в UTC</param>
public record EntityChangedEvent<TEntityDto>(
    string EventType,
    int EntityId,
    TEntityDto? Payload,
    DateTime OccurredAt);
