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
    IReadOnlyList<TicketResponse> GetAll();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    TicketResponse? GetById(int id);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    TicketResponse? Create(TicketRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    RepositoryChangeResult Update(int id, TicketRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    bool Delete(int id);

}
