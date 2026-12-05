using DryCleaning.Contracts.Dto;

namespace DryCleaning.Contracts.Interfaces;

/// <summary>Операции сервиса клиентов.</summary>
public interface IClientService
{
    /// <summary>Возвращает список клиентов.</summary>
    public Task<IReadOnlyList<ClientDto>> GetAllAsync();

    /// <summary>Возвращает клиента по идентификатору.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<ClientDto?> GetByIdAsync(int id);

    /// <summary>Добавляет клиента.</summary>
    /// <param name="client">Данные клиента.</param>
    public Task<ClientDto> AddAsync(ClientEditDto client);

    /// <summary>Обновляет данные клиента.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="client">Данные клиента.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(int id, ClientEditDto client);

    /// <summary>Удаляет клиента.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Возвращает до пяти клиентов с наибольшим количеством сданных изделий за период.</summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="end">Конец периода исключительно.</param>
    public Task<IReadOnlyList<TopClientDto>> GetTopClientsAsync(DateTime start, DateTime end);

    /// <summary>Возвращает клиента с наибольшей суммой по выданным заказам.</summary>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<TopSpenderDto?> GetTopSpenderAsync();

    /// <summary>Возвращает максимальную длительность обработки и клиентов с такими заказами.</summary>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<LongestProcessingDto?> GetLongestProcessingOrderAsync();
}
