namespace Salon.Contracts.Dtos;

/// <summary>
/// Информация о мастере, подходящем по стажу.
/// </summary>
public class ExperiencedMasterDto
{
    /// <summary>Уникальный идентификатор мастера.</summary>
    public Guid Id { get; set; }

    /// <summary>ФИО мастера.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Специализация мастера.</summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>Стаж работы в годах.</summary>
    public int ExperienceYears { get; set; }
}