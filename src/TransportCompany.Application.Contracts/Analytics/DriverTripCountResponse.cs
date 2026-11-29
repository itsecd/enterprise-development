using TransportCompany.Application.Contracts.Drivers;

namespace TransportCompany.Application.Contracts.Analytics;

/// <summary>
/// Результат аналитики: водитель и количество его рейсов
/// </summary>
public record DriverTripCountResponse
{
    /// <summary>
    /// Данные водителя
    /// </summary>
    public required DriverResponse Driver { get; init; }

    /// <summary>
    /// Количество рейсов
    /// </summary>
    public int TripCount { get; init; }
}