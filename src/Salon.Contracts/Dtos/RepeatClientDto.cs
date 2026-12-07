namespace Salon.Contracts.Dtos;

/// <summary>
/// Статистика по повторным записям конкретного клиента.
/// </summary>
public class RepeatClientDto
{
    /// <summary>Уникальный идентификатор клиента.</summary>
    public Guid ClientId { get; set; }

    /// <summary>ФИО клиента.</summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Общее количество записей клиента за период.</summary>
    public int Total { get; set; }

    /// <summary>Количество повторных записей.</summary>
    public int Repeat { get; set; }
}