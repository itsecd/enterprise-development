namespace DryCleaning.Domain.Interfaces;

/// <summary>Хранилище клиентов.</summary>
public interface IClientRepository
{
    /// <summary>Возвращает список клиентов.</summary>
    public Task<IReadOnlyList<Client>> GetAllAsync();

    /// <summary>Возвращает клиента по идентификатору.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<Client?> GetByIdAsync(int id);

    /// <summary>Добавляет клиента.</summary>
    /// <param name="client">Данные клиента.</param>
    public Task<Client> AddAsync(Client client);

    /// <summary>Обновляет данные клиента.</summary>
    /// <param name="client">Данные клиента.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(Client client);

    /// <summary>Удаляет клиента.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);
}
