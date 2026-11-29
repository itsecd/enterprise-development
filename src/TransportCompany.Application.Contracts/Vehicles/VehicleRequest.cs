using System.ComponentModel.DataAnnotations;

namespace TransportCompany.Application.Contracts.Vehicles;

/// <summary>
/// Запрос на добавление или обновление транспортного средства
/// </summary>
public record VehicleRequest
{
    /// <summary>
    /// Государственный регистрационный номер
    /// </summary>
    [Required, StringLength(20, MinimumLength = 4)]
    public required string LicensePlate { get; init; }

    /// <summary>
    /// Идентификатор модели транспортного средства
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ModelId { get; init; }
}