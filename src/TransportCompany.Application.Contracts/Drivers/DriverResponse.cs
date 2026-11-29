using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Drivers;

/// <summary>
/// Данные водителя транспортного средства
/// </summary>
public record DriverResponse : IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Номер паспорта
    /// </summary>
    public required string PassportNumber { get; init; }

    /// <summary>
    /// Фамилия
    /// </summary>
    public required string LastName { get; init; }

    /// <summary>
    /// Имя
    /// </summary>
    public required string FirstName { get; init; }

    /// <summary>
    /// Отчество (может отсутствовать)
    /// </summary>
    public string? Patronymic { get; init; }

    /// <summary>
    /// Стаж вождения в годах
    /// </summary>
    public int Experience { get; init; }

    /// <summary>
    /// Категория водительских прав
    /// </summary>
    public LicenseCategory LicenseCategory { get; init; }
}