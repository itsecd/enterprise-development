using System.ComponentModel.DataAnnotations;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Trips;

/// <summary>
/// Запрос на создание или обновление рейса
/// </summary>
public record TripRequest
{
    /// <summary>
    /// Идентификатор водителя
    /// </summary>
    [Range(1, int.MaxValue)]
    public int DriverId { get; init; }

    /// <summary>
    /// Идентификатор транспортного средства
    /// </summary>
    [Range(1, int.MaxValue)]
    public int VehicleId { get; init; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    /// <summary>
    /// Пункт отправления
    /// </summary>
    [Required, StringLength(150, MinimumLength = 1)]
    public required string DeparturePoint { get; init; }

    /// <summary>
    /// Пункт назначения
    /// </summary>
    [Required, StringLength(150, MinimumLength = 1)]
    public required string DestinationPoint { get; init; }

    /// <summary>
    /// Дата отправления
    /// </summary>
    public DateOnly DepartureDate { get; init; }

    /// <summary>
    /// Вес груза в тоннах
    /// </summary>
    [Range(0.01, 500.0)]
    public double CargoWeight { get; init; }

    /// <summary>
    /// Стоимость перевозки
    /// </summary>
    [Range(typeof(decimal), "0.01", "100000000", ParseLimitsInInvariantCulture = true)]
    public decimal Cost { get; init; }

    /// <summary>
    /// Статус рейса
    /// </summary>
    [EnumDataType(typeof(TripStatus))]
    public TripStatus Status { get; init; }
}