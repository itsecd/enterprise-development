using Museum.Contracts;

namespace Museum.Application.Repositories;

/// <summary>
/// Предоставляет операции с данными выставок.
/// </summary>
public interface IExhibitionsRepository
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    IReadOnlyList<ExhibitionResponse> GetAll();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    ExhibitionResponse? GetById(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    ExhibitionResponse Create(ExhibitionRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    bool Update(int id, ExhibitionRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    bool Delete(int id);

}
