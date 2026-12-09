namespace VetClinic.Domain.Models;

/// <summary>
/// Специализация врача
/// </summary>
public class Specialization
{
    /// <summary>
    /// Идентификатор специализации
    /// </summary>
    public int SpecializationId { get; set; }

    /// <summary>
    /// Название специализации
    /// </summary>
    public required string SpecializationName { get; set; }

    /// <summary>
    /// Вид животного, с которым работает специализация, null если специализация общая
    /// </summary>
    public AnimalSpecies? FocusSpecies { get; set; }
}