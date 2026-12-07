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
    Task<IReadOnlyList<ExhibitionResponse>> GetAllAsync();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<ExhibitionResponse?> GetByIdAsync(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    Task<ExhibitionResponse> CreateAsync(ExhibitionRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    Task<bool> UpdateAsync(int id, ExhibitionRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<bool> DeleteAsync(int id);

}
