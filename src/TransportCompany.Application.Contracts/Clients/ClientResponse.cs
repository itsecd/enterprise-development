using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Contracts.Clients;

/// <summary>
/// Данные клиента транспортной компании
/// </summary>
public record ClientResponse : IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// ФИО или название организации
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Полное наименование для вывода
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// Контактный телефон
    /// </summary>
    public required string Phone { get; init; }

    /// <summary>
    /// Тип клиента
    /// </summary>
    public ClientType Type { get; init; }

    /// <summary>
    /// Форма юридического лица
    /// </summary>
    public string? LegalForm { get; init; }
}