using FitnessClub.Contracts.Dtos.Trainers;

namespace FitnessClub.Application.Services;

/// <summary>
/// Операции с тренерами.
/// </summary>
public interface ITrainerService
{
    /// <summary>
    /// Получить всех тренеров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список всех тренеров.</returns>
    public Task<IReadOnlyList<TrainerDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Данные тренера или null, если тренер не найден.</returns>
    public Task<TrainerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    public Task<IReadOnlyList<TrainerDto>> GetExperiencedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>До пяти тренеров с наибольшим количеством записей на занятия.</returns>
    public Task<IReadOnlyList<PopularTrainerDto>> GetTopFiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Создать нового тренера.
    /// </summary>
    /// <param name="dto">Данные для создания тренера.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданный тренер.</returns>
    public Task<TrainerDto> CreateAsync(CreateTrainerDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если тренер успешно обновлён, иначе false.</returns>
    public Task<bool> UpdateAsync(int id, CreateTrainerDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если тренер удалён, иначе false.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
