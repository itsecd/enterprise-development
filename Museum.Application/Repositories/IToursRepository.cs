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
    Task<IReadOnlyList<TourResponse>> GetAllAsync();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<TourResponse?> GetByIdAsync(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    Task<TourResponse> CreateAsync(TourRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    Task<bool> UpdateAsync(int id, TourRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<bool> DeleteAsync(int id);

}
