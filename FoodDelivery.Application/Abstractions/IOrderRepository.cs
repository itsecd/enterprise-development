using FoodDelivery.Domain;

namespace FoodDelivery.Application.Abstractions;

/// <summary>
/// Контракт репозитория заказов с генерацией идентификаторов позиций заказа.
/// </summary>
public interface IOrderRepository : IRepository<Order, int>
{
    /// <summary>
    /// Генерирует следующий уникальный идентификатор для позиции заказа.
    /// </summary>
    /// <returns>Сгенерированный идентификатор позиции заказа.</returns>
    public int GenerateNextOrderItemId();
}
