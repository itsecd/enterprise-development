namespace FitnessClub.Contracts.Dtos.Trainers;

/// <summary>
/// Данные тренера и количество записей на его занятия.
/// </summary>
/// <param name="Trainer">Данные тренера.</param>
/// <param name="TrainingCount">Количество записей на занятия к тренеру.</param>
public record PopularTrainerDto(TrainerDto Trainer, int TrainingCount);
