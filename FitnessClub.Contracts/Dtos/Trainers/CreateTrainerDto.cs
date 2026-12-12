
using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Enums;

namespace FitnessClub.Contracts.Dtos.Trainers;

/// <summary>
/// Данные для создания и изменения тренера.
/// </summary>
public class CreateTrainerDto
{
    /// <summary>
    /// Номер паспорта тренера.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public required string PassportNumber
    {
        get;
        set => field = value?.Trim(' ') ?? string.Empty;
    }

    /// <summary>
    /// ФИО тренера.
    /// </summary>
    [Required]
    [MaxLength(150)]
    public required string FullName { get; set; }

    /// <summary>
    /// Пол тренера.
    /// </summary>
    [EnumDataType(typeof(Gender))]
    public Gender Gender { get; set; }

    /// <summary>
    /// Дата рождения тренера.
    /// </summary>
    public DateOnly BirthDate { get; set; }

    /// <summary>
    /// Идентификатор специализации тренера.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int SpecializationId { get; set; }

    /// <summary>
    /// Стаж работы тренера в годах.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int WorkExperience { get; set; }
}
