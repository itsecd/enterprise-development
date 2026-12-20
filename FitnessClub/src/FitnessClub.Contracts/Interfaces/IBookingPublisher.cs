using FitnessClub.Contracts.Dtos.Edit;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>
/// Отправляет заявку на создание бронирования
/// </summary>
public interface IBookingPublisher
{
    /// <summary>
    /// Передаёт заявку в брокер сообщений
    /// </summary>
    public Task PublishAsync(BookingEditDto booking, CancellationToken cancellationToken = default);
}
