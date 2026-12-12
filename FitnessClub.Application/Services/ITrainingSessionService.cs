using FitnessClub.Contracts.Dtos.TrainingSessions;

namespace FitnessClub.Application.Services;

/// <summary>
/// Операции с записями на занятия.
/// </summary>
public interface ITrainingSessionService
{
    /// <summary>
    /// Получить все записи на занятия.
    /// </summary>
    /// <returns>Список записей на занятия.</returns>
    public IReadOnlyList<TrainingSessionDto> GetAll();

    /// <summary>
    /// Получить запись на занятие по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Данные записи или null, если запись не найдена.</returns>
    public TrainingSessionDto? GetById(int id);

    /// <summary>
    /// Получить занятия за текущий месяц в выбранном зале.
    /// </summary>
    /// <param name="gymId">Идентификатор зала.</param>
    /// <returns>Список занятий или null, если зал не найден.</returns>
    public IReadOnlyList<TrainingSessionDto>? GetCurrentMonthByGym(int gymId);

    /// <summary>
    /// Создать запись на занятие.
    /// </summary>
    /// <param name="dto">Данные для создания записи.</param>
    /// <returns>Созданная запись на занятие.</returns>
    public TrainingSessionDto Create(CreateTrainingSessionDto dto);

    /// <summary>
    /// Обновить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Новые данные записи.</param>
    /// <returns>true при успешном обновлении, иначе false.</returns>
    public bool Update(int id, CreateTrainingSessionDto dto);

    /// <summary>
    /// Удалить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>true при успешном удалении, иначе false.</returns>
    public bool Delete(int id);
}
