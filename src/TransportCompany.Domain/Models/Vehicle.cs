using TransportCompany.Domain.Common;

namespace TransportCompany.Domain.Models;

/// <summary>
/// Транспортное средство
/// </summary>
public class Vehicle : IEntity
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Государственный регистрационный номер
    /// </summary>
    public required string LicensePlate { get; set; }

    /// <summary>
    /// Модель транспортного средства
    /// </summary>
    public required VehicleModel Model { get; set; }
}