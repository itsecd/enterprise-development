using Museum.Contracts;

namespace Museum.Application.Repositories;

/// <summary>
/// Предоставляет операции с данными экскурсий.
/// </summary>
public interface IToursRepository
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    IReadOnlyList<TourResponse> GetAll();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    TourResponse? GetById(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    TourResponse Create(TourRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    bool Update(int id, TourRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    bool Delete(int id);

}
