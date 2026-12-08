using System.ComponentModel.DataAnnotations;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.VehicleModels;

/// <summary>
/// Запрос на создание или обновление модели транспортного средства
/// </summary>
public record VehicleModelRequest
{
    /// <summary>
    /// Марка
    /// </summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Brand { get; init; }

    /// <summary>
    /// Название модели
    /// </summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>
    /// Грузоподъёмность в тоннах
    /// </summary>
    [Range(0.1, 200.0)]
    public double Capacity { get; init; }

    /// <summary>
    /// Требуемая категория водительских прав
    /// </summary>
    [EnumDataType(typeof(LicenseCategory))]
    public LicenseCategory RequiredLicenseCategory { get; init; }

    /// <summary>
    /// Тип кузова
    /// </summary>
    [EnumDataType(typeof(BodyType))]
    public BodyType BodyType { get; init; }

    /// <summary>
    /// Объём кузова в кубических метрах
    /// </summary>
    [Range(0.1, 500.0)]
    public double BodyVolume { get; init; }
}