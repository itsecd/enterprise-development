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
    /// <returns>Список всех клиентов.</returns>
    public IReadOnlyList<ClientDto> GetAll();

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Данные клиента или null, если клиент не найден.</returns>
    public ClientDto? GetById(int id);

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <returns>Список клиентов с просроченными абонементами, отсортированный по ФИО.</returns>
    public IReadOnlyList<ClientDto> GetExpiredSubscriptions();

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    /// <returns>Созданный клиент.</returns>
    public ClientDto Create(CreateClientDto dto);

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <returns>true, если клиент успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateClientDto dto);

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>true, если клиент удалён, иначе false.</returns>
    public bool Delete(int id);
}
