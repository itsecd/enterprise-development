namespace Salon.Contracts.Dtos;

/// <summary>
/// Информация о клиенте, который ходит к нескольким мастерам.
/// </summary>
public class LoyalClientDto
{
    /// <summary>Уникальный идентификатор клиента.</summary>
    public Guid ClientId { get; set; }

    /// <summary>ФИО клиента.</summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Дата рождения клиента.</summary>
    public DateOnly BirthDate { get; set; }

    /// <summary>Количество уникальных мастеров, к которым записан клиент.</summary>
    public int MastersCount { get; set; }
}