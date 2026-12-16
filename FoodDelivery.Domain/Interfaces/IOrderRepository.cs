using FoodDelivery.Domain.Model;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория заказов с поддержкой пакетного добавления
/// </summary>
public interface IOrderRepository : IRepository<Order, int>
{
    /// <summary>
    /// Пакетное создание списка заказов в рамках одной транзакции сохранения
    /// </summary>
    public Task<IList<Order>> CreateRange(IList<Order> entities);
}
