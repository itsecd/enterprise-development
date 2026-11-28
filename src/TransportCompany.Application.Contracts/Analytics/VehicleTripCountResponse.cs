using TransportCompany.Application.Contracts.Vehicles;

namespace TransportCompany.Application.Contracts.Analytics;

/// <summary>
/// Результат аналитики: транспортное средство и количество его рейсов
/// </summary>
public record VehicleTripCountResponse
{
    /// <summary>
    /// Данные транспортного средства
    /// </summary>
    public required VehicleResponse Vehicle { get; init; }

    /// <summary>
    /// Количество рейсов
    /// </summary>
    public int TripCount { get; init; }
}