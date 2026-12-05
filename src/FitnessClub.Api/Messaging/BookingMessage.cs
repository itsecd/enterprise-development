using FitnessClub.Contracts.Dto;

namespace FitnessClub.Api.Messaging;

/// <summary>Конверт сообщения Kafka: контракт записи и момент его получения API.</summary>
public sealed record BookingMessage(BookingImportDto Booking, DateTime CreatedAtUtc);
