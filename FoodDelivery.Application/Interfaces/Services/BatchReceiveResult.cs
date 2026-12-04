using FoodDelivery.Contracts.Dtos.Orders;

namespace FoodDelivery.Application.Interfaces.Services;

/// <summary>
/// Результат приёма пакета контрактов
/// </summary>
/// <param name="Saved">Количество успешно сохранённых заказов</param>
/// <param name="Rejected">Список отсеянных заказов с причинами</param>
public record BatchReceiveResult(int Saved, IList<RejectedOrder> Rejected);

/// <summary>
/// Информация об отсеянном заказе
/// </summary>
/// <param name="Order">Контракт заказа</param>
/// <param name="Reason">Причина отсева</param>
public record RejectedOrder(OrderCreateUpdateDto Order, string Reason);