using DryCleaning.Contracts.Dto;

namespace DryCleaning.Contracts.Interfaces;

/// <summary>Операции сервиса заказов.</summary>
public interface IOrderService
{
    /// <summary>Возвращает список заказов.</summary>
    public Task<IReadOnlyList<OrderDto>> GetAllAsync();

    /// <summary>Возвращает заказы указанного клиента.</summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<IReadOnlyList<OrderDto>?> GetByClientIdAsync(int clientId);

    /// <summary>Возвращает заказ по идентификатору.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<OrderDto?> GetByIdAsync(int id);

    /// <summary>Добавляет заказ.</summary>
    /// <param name="order">Данные заказа.</param>
    public Task<OrderDto> AddAsync(OrderCreateDto order);

    /// <summary>Обновляет данные заказа.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="order">Данные заказа.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(int id, OrderEditDto order);

    /// <summary>Удаляет заказ.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Возвращает заказы в обработке по дате приёма.</summary>
    public Task<IReadOnlyList<OrderDto>> GetInProgressAsync();
}
