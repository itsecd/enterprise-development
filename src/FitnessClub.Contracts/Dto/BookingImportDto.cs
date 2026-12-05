namespace FitnessClub.Contracts.Dto;

/// <summary>Контракт записи на занятие, передаваемый сервисом генерации.</summary>
public sealed record BookingImportDto(
    Guid Id,
    Guid ClientId,
    Guid TrainerId,
    string HallName,
    DateTime ScheduledAt,
    bool IsTrial);
