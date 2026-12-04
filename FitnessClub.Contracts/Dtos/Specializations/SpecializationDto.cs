
namespace FitnessClub.Contracts.Dtos.Specializations;

/// <summary>
/// Данные специализации для передачи через API.
/// </summary>
/// <param name="Id">Идентификатор специализации.</param>
/// <param name="Name">Название специализации.</param>
public record SpecializationDto(int Id, string Name);
