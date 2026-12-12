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
    /// <returns>Список всех тренеров.</returns>
    public IReadOnlyList<TrainerDto> GetAll();

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Данные тренера или null, если тренер не найден.</returns>
    public TrainerDto? GetById(int id);

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    public IReadOnlyList<TrainerDto> GetExperienced();

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <returns>До пяти тренеров с наибольшим количеством записей на занятия.</returns>
    public IReadOnlyList<PopularTrainerDto> GetTopFive();

    /// <summary>
    /// Создать нового тренера.
    /// </summary>
    /// <param name="dto">Данные для создания тренера.</param>
    /// <returns>Созданный тренер.</returns>
    public TrainerDto Create(CreateTrainerDto dto);

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <returns>true, если тренер успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateTrainerDto dto);

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <returns>true, если тренер удалён, иначе false.</returns>
    public bool Delete(int id);
}
