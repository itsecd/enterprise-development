using FitnessClub.Contracts.Dtos.Clients;

namespace FitnessClub.Application.Services;

/// <summary>
/// Операции с клиентами фитнес-клуба.
/// </summary>
public interface IClientService
{
    /// <summary>
    /// Получить всех клиентов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список всех клиентов.</returns>
    public Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Данные клиента или null, если клиент не найден.</returns>
    public Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список клиентов с просроченными абонементами, отсортированный по ФИО.</returns>
    public Task<IReadOnlyList<ClientDto>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданный клиент.</returns>
    public Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если клиент успешно обновлён, иначе false.</returns>
    public Task<bool> UpdateAsync(int id, CreateClientDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если клиент удалён, иначе false.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
