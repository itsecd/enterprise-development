using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Trips;

/// <summary>
/// Данные рейса транспортного средства
/// </summary>
public record TripResponse : IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Водитель
    /// </summary>
    public required DriverResponse Driver { get; init; }

    /// <summary>
    /// Транспортное средство
    /// </summary>
    public required VehicleResponse Vehicle { get; init; }

    /// <summary>
    /// Клиент
    /// </summary>
    public required ClientResponse Client { get; init; }

    /// <summary>
    /// Пункт отправления
    /// </summary>
    public required string DeparturePoint { get; init; }

    /// <summary>
    /// Пункт назначения
    /// </summary>
    public required string DestinationPoint { get; init; }

    /// <summary>
    /// Дата отправления
    /// </summary>
    public DateOnly DepartureDate { get; init; }

    /// <summary>
    /// Вес груза в тоннах
    /// </summary>
    public double CargoWeight { get; init; }

    /// <summary>
    /// Стоимость перевозки
    /// </summary>
    public decimal Cost { get; init; }

    /// <summary>
    /// Статус рейса
    /// </summary>
    public TripStatus Status { get; init; }

    /// <summary>
    /// Признак того, что рейс находится в процессе выполнения
    /// </summary>
    public bool IsActive { get; init; }
}