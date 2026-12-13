using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts;

/// <summary>Данные для обновления сведений об автомобиле.</summary>
public sealed record UpdateCarInput
{
    /// <summary>Государственный регистрационный номер.</summary>
    [Required, StringLength(16)]
    public required string GovNumber { get; init; }

    /// <summary>Марка автомобиля.</summary>
    [Required, StringLength(80)]
    public required string Brand { get; init; }

    /// <summary>Модель автомобиля.</summary>
    [Required, StringLength(80)]
    public required string Model { get; init; }

    /// <summary>Год выпуска.</summary>
    [Range(1886, 2100)]
    public int Year { get; init; }
}
