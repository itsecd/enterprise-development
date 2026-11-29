using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.VehicleModels;

/// <summary>
/// Данные модели транспортного средства (справочник)
/// </summary>
public record VehicleModelResponse : IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Марка
    /// </summary>
    public required string Brand { get; init; }

    /// <summary>
    /// Название модели
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Грузоподъёмность в тоннах
    /// </summary>
    public double Capacity { get; init; }

    /// <summary>
    /// Требуемая категория водительских прав
    /// </summary>
    public LicenseCategory RequiredLicenseCategory { get; init; }

    /// <summary>
    /// Тип кузова
    /// </summary>
    public BodyType BodyType { get; init; }

    /// <summary>
    /// Объём кузова в кубических метрах
    /// </summary>
    public double BodyVolume { get; init; }
}