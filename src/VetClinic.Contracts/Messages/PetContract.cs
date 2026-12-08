using VetClinic.Domain.Enums;

namespace VetClinic.Contracts.Messages;

/// <summary>
/// Данные питомца из контракта на приём
/// </summary>
public sealed record PetContract(
    string Name,
    AnimalSpecies Species,
    int BreedId,
    DateOnly BirthDate,
    double Weight);
