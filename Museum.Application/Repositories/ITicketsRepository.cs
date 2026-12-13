using Museum.Contracts;

namespace Museum.Application.Repositories;

/// <summary>
/// Предоставляет операции с данными билетов.
/// </summary>
public interface ITicketsRepository
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    Task<IReadOnlyList<TicketResponse>> GetAllAsync();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<TicketResponse?> GetByIdAsync(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    Task<TicketResponse?> CreateAsync(TicketRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    Task<RepositoryChangeResult> UpdateAsync(int id, TicketRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    Task<bool> DeleteAsync(int id);

}
