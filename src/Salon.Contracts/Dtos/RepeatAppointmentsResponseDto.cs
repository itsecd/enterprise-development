namespace Salon.Contracts.Dtos;

/// <summary>
/// Ответ API со статистикой повторных записей за месяц.
/// </summary>
public class RepeatAppointmentsResponseDto
{
    /// <summary>Дата начала периода.</summary>
    public DateTime PeriodStart { get; set; }

    /// <summary>Дата окончания периода.</summary>
    public DateTime PeriodEnd { get; set; }

    /// <summary>Общее количество повторных записей у всех клиентов.</summary>
    public int TotalRepeats { get; set; }

    /// <summary>Информация по клиентам.</summary>
    public List<RepeatClientDto> Clients { get; set; } = [];
}