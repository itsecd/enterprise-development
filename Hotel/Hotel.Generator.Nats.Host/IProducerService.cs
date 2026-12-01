using Hotel.Application.Contracts.Bookings;

namespace Hotel.Generator.Nats.Host;

/// <summary>
/// Определяет отправку сгенерированных бронирований
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет пакет бронирований
    /// </summary>
    /// <param name="batch">Пакет бронирований</param>
    /// <param name="cancellationToken">Токен отмены отправки</param>
    public Task SendAsync(IReadOnlyList<CreateBookingDto> batch, CancellationToken cancellationToken);
}