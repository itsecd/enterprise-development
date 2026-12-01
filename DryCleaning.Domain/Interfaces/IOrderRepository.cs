namespace DryCleaning.Domain.Interfaces;

/// <summary>Хранилище заказов.</summary>
public interface IOrderRepository
{
    /// <summary>Возвращает список заказов.</summary>
    public Task<IReadOnlyList<Order>> GetAllAsync();

    /// <summary>Возвращает заказы указанного клиента.</summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    public Task<IReadOnlyList<Order>> GetByClientIdAsync(int clientId);

    /// <summary>Возвращает заказ по идентификатору.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>Результат запроса или null, если соответствующие данные отсутствуют.</returns>
    public Task<Order?> GetByIdAsync(int id);

    /// <summary>Добавляет заказ.</summary>
    /// <param name="order">Данные заказа.</param>
    public Task<Order> AddAsync(Order order);

    /// <summary>Обновляет данные заказа.</summary>
    /// <param name="order">Данные заказа.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> UpdateAsync(Order order);

    /// <summary>Удаляет заказ.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>true, если запись найдена и операция выполнена.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>Проверяет, есть ли заказы у клиента.</summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    public Task<bool> HasOrdersForClientAsync(int clientId);

    /// <summary>Проверяет, есть ли заказы с указанным изделием.</summary>
    /// <param name="itemId">Идентификатор изделия.</param>
    public Task<bool> HasOrdersForItemAsync(int itemId);
}
