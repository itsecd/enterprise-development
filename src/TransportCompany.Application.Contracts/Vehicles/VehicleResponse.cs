using TransportCompany.Application.Contracts.VehicleModels;

namespace TransportCompany.Application.Contracts.Vehicles;

/// <summary>
/// Данные транспортного средства
/// </summary>
public record VehicleResponse : IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Государственный регистрационный номер
    /// </summary>
    public required string LicensePlate { get; init; }

    /// <summary>
    /// Модель транспортного средства
    /// </summary>
    public required VehicleModelResponse Model { get; init; }
}