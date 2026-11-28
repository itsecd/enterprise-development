using Hotel.Application.Contracts.Bookings;

namespace Hotel.Generator.Services;

/// <summary>
/// Определяет отправку сгенерированных бронирований
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет пакет бронирований
    /// </summary>
    public Task SendAsync(IReadOnlyList<CreateBookingDto> batch, CancellationToken cancellationToken);
}