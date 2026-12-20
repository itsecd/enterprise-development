using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с заказами.</summary>
public interface IOrderService : ICrudService<OrderInput, OrderInput, OrderResponse>
{
    /// <summary>Сохраняет заказ и отметку доставки одной операцией. Возвращает false для уже обработанного сообщения.</summary>
    public Task<bool> ImportAsync(GeneratedOrderMessage message, CancellationToken cancellationToken);

    /// <summary>Задаёт даты приёма и выдачи автомобиля по существующему заказу.</summary>
    public Task UpdateDatesAsync(int id, OrderDatesInput input, CancellationToken cancellationToken);
}
