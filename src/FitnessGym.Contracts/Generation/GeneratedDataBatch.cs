using FitnessGym.Contracts.Dto;

namespace FitnessGym.Contracts.Generation;

/// <summary>
/// Связанный пакет данных. Ссылки в DTO — индексы элементов соответствующих списков
/// внутри пакета, начиная с нуля. Идентификаторы базы назначает только сервер.
/// </summary>
public sealed record GeneratedDataBatch
{
    public Guid MessageId { get; init; }
    public int Version { get; init; } = 1;
    public IReadOnlyList<UpsertSpecializationDto> Specializations { get; init; } = [];
    public IReadOnlyList<UpsertClientDto> Clients { get; init; } = [];
    public IReadOnlyList<UpsertTrainerDto> Trainers { get; init; } = [];
    public IReadOnlyList<UpsertTrainingSessionDto> Sessions { get; init; } = [];
}
