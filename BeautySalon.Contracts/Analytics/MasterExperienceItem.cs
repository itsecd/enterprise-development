/// <summary>
/// Информация о мастере для аналитики.
/// </summary>
public class MasterExperienceItem
{
    /// <summary>
    /// Идентификатор мастера.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// ФИО мастера.
    /// </summary>
    public required string FullName { get; set; }
    /// <summary>
    /// Специализация мастера.
    /// </summary>
    public required string Specialization { get; set; }
    /// <summary>
    /// Стаж работы мастера в годах.
    /// </summary>
    public int ExperienceYears { get; set; }
}