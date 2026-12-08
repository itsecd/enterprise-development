using System.ComponentModel.DataAnnotations;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Drivers;

/// <summary>
/// Запрос на создание или обновление данных водителя
/// </summary>
public record DriverRequest
{
    /// <summary>
    /// Номер паспорта
    /// </summary>
    [Required, StringLength(20, MinimumLength = 6)]
    public required string PassportNumber { get; init; }

    /// <summary>
    /// Фамилия
    /// </summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string LastName { get; init; }

    /// <summary>
    /// Имя
    /// </summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string FirstName { get; init; }

    /// <summary>
    /// Отчество (может отсутствовать)
    /// </summary>
    [StringLength(100)]
    public string? Patronymic { get; init; }

    /// <summary>
    /// Стаж вождения в годах
    /// </summary>
    [Range(0, 80)]
    public int Experience { get; init; }

    /// <summary>
    /// Категория водительских прав
    /// </summary>
    [EnumDataType(typeof(LicenseCategory))]
    public LicenseCategory LicenseCategory { get; init; }
}