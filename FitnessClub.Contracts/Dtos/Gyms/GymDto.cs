
namespace FitnessClub.Contracts.Dtos.Gyms;

/// <summary>
/// Данные зала для передачи через API.
/// </summary>
/// <param name="Id">Идентификатор зала.</param>
/// <param name="Name">Название зала.</param>
public record GymDto(int Id, string Name);
