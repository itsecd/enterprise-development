
namespace FitnessClub.Contracts.Dtos.TrainingSessions;

/// <summary>
/// Данные записи на занятие для передачи через API.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="ClientName">ФИО клиента.</param>
/// <param name="TrainerId">Идентификатор тренера.</param>
/// <param name="TrainerName">ФИО тренера.</param>
/// <param name="StartsAt">Дата и время начала занятия.</param>
/// <param name="EndsAt">Дата и время окончания занятия.</param>
/// <param name="GymId">Идентификатор зала.</param>
/// <param name="GymName">Название зала.</param>
/// <param name="IsTrial">Флаг пробного занятия.</param>
public record TrainingSessionDto(
    int Id,
    int ClientId,
    string ClientName,
    int TrainerId,
    string TrainerName,
    DateTime StartsAt,
    DateTime? EndsAt,
    int GymId,
    string GymName,
    bool IsTrial);
