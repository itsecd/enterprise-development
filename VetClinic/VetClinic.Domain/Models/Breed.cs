namespace VetClinic.Domain.Models;

/// <summary>
/// Порода животного
/// </summary>
public class Breed
{
    /// <summary>
    /// Идентификатор породы
    /// </summary>
    public int BreedId { get; set; }

    /// <summary>
    /// Вид животного
    /// </summary>
    public AnimalSpecies Species { get; set; }

    /// <summary>
    /// Название породы
    /// </summary>
    public required string BreedName { get; set; }
}