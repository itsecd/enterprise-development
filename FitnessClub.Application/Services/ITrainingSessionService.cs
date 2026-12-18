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
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список записей на занятия.</returns>
    public Task<IReadOnlyList<TrainingSessionDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить запись на занятие по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Данные записи или null, если запись не найдена.</returns>
    public Task<TrainingSessionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить занятия за текущий месяц в выбранном зале.
    /// </summary>
    /// <param name="gymId">Идентификатор зала.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список занятий или null, если зал не найден.</returns>
    public Task<IReadOnlyList<TrainingSessionDto>?> GetCurrentMonthByGymAsync(
        int gymId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Создать запись на занятие.
    /// </summary>
    /// <param name="dto">Данные для создания записи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданная запись на занятие.</returns>
    public Task<TrainingSessionDto> CreateAsync(
        CreateTrainingSessionDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Новые данные записи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true при успешном обновлении, иначе false.</returns>
    public Task<bool> UpdateAsync(
        int id,
        CreateTrainingSessionDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true при успешном удалении, иначе false.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
