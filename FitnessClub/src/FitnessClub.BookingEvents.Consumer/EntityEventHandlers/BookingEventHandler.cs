using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;

namespace FitnessClub.BookingEvents.Consumer.EntityEventHandlers;

public sealed class BookingEventHandler(
    ILogger<BookingEventHandler> logger) : IEntityEventHandler<BookingDto>
{
    public Task HandleAsync(
        EntityChangedEvent<BookingDto> entityEvent,
        CancellationToken cancellationToken)
    {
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
