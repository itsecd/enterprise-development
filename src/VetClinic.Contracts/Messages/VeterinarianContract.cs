namespace VetClinic.Contracts.Messages;

/// <summary>
/// Данные врача из контракта на приём
/// </summary>
public sealed record VeterinarianContract(
    string PassportNumber,
    string FullName,
    int SpecializationId,
    int BirthYear,
    int ExperienceYears);
