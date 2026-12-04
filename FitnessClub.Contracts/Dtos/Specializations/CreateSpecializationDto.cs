
using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Contracts.Dtos.Specializations;

/// <summary>
/// Данные для создания и изменения специализации.
/// </summary>
public class CreateSpecializationDto
{
    /// <summary>
    /// Название специализации.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }
}
