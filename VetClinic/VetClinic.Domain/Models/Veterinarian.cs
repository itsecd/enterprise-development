namespace VetClinic.Domain.Models;

/// <summary>
/// Ветеринарный врач
/// </summary>
public class Veterinarian
{
    /// <summary>
    /// Идентификатор врача
    /// </summary>
    public int VeterinarianId { get; set; }

    /// <summary>
    /// Номер паспорта врача
    /// </summary>
    public required string VeterinarianPassportNumber { get; set; }

    /// <summary>
    /// ФИО врача
    /// </summary>
    public required string VeterinarianFullName { get; set; }

    /// <summary>
    /// Год рождения врача
    /// </summary>
    public int VeterinarianBirthYear { get; set; }

    /// <summary>
    /// Специализация врача
    /// </summary>
    public Specialization? Specialization { get; set; }

    /// <summary>
    /// Стаж работы в годах
    /// </summary>
    public int WorkExperienceYears { get; set; }
}