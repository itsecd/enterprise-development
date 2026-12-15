using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;

namespace FitnessClub.EntityEvents.Consumer.EntityEventHandlers;

public sealed class BookingEventHandler(
    ILogger<BookingEventHandler> logger)
    : IEntityEventHandler<BookingDto>
{
    public Task HandleAsync(
        EntityChangedEvent<BookingDto> entityEvent,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        switch (entityEvent.EventType)
        {
            case "BookingCreated":
            case "BookingUpdated":
            case "BookingGenerated":
                if (entityEvent.Payload is null)
                {
                    throw new InvalidDataException("Отсутствует Payload бронирования.");
                }
                break;
            case "BookingDeleted":
                break;
            default:
                throw new InvalidDataException($"Неизвестный тип события: {entityEvent.EventType}");
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Получено событие {EventType} для бронирования {BookingId}",
                entityEvent.EventType,
                entityEvent.EntityId);
        }
        return Task.CompletedTask;
    }
}