namespace Salon.Contracts.Dtos;

/// <summary>
/// Информация об услуге в топе популярности.
/// </summary>
public class TopServiceDto
{
    /// <summary>Уникальный идентификатор услуги.</summary>
    public Guid ServiceId { get; set; }

    /// <summary>Название услуги.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Категория услуги.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Количество записей на эту услугу.</summary>
    public int Count { get; set; }
}