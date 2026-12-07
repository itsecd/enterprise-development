using Museum.Contracts;

namespace Museum.Application.Repositories;

/// <summary>
/// Предоставляет операции с данными посетителей.
/// </summary>
public interface IVisitorsRepository
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    Task<IReadOnlyList<VisitorResponse>> GetAllAsync();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<VisitorResponse?> GetByIdAsync(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    Task<VisitorResponse> CreateAsync(VisitorRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    Task<bool> UpdateAsync(int id, VisitorRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<bool> DeleteAsync(int id);

}
