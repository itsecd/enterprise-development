namespace VetClinic.Domain.Models;

/// <sammary>
/// Порода животного
/// </sammary>

public class Breed
{
    /// <sammary>
    /// Идентификатор породы
    /// </sammary>

    public int BreedId {get; set;}

    /// <sammary>
    /// Вид животного
    /// </sammary>

    public AnimalSpecies Spices {get; set;}

    /// <sammary>
    /// Название породы
    /// </sammary>

    public required string BreedName {get; set;}
}