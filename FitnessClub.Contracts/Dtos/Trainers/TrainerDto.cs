
using FitnessClub.Domain.Enums;

namespace FitnessClub.Contracts.Dtos.Trainers;

/// <summary>
/// Данные тренера для передачи через API.
/// </summary>
/// <param name="Id">Идентификатор тренера.</param>
/// <param name="PassportNumber">Номер паспорта тренера.</param>
/// <param name="FullName">ФИО тренера.</param>
/// <param name="Gender">Пол тренера.</param>
/// <param name="BirthDate">Дата рождения тренера.</param>
/// <param name="SpecializationId">Идентификатор специализации тренера.</param>
/// <param name="SpecializationName">Название специализации тренера.</param>
/// <param name="WorkExperience">Стаж работы тренера в годах.</param>
/// <param name="TrainingCount">Количество тренировок тренера.</param>
public record TrainerDto(
    int Id,
    string PassportNumber,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    int SpecializationId,
    string SpecializationName,
    int WorkExperience,
    int TrainingCount);
