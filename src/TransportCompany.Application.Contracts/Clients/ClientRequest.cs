using System.ComponentModel.DataAnnotations;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Clients;

/// <summary>
/// Запрос на создание или обновление данных клиента
/// </summary>
public record ClientRequest
{
    /// <summary>
    /// ФИО или название организации
    /// </summary>
    [Required, StringLength(200, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>
    /// Контактный телефон
    /// </summary>
    [Required, Phone, StringLength(30, MinimumLength = 5)]
    public required string Phone { get; init; }

    /// <summary>
    /// Тип клиента
    /// </summary>
    [EnumDataType(typeof(ClientType))]
    public ClientType Type { get; init; }

    /// <summary>
    /// Форма юридического лица
    /// </summary>
    [StringLength(20)]
    public string? LegalForm { get; init; }
}