namespace FoodDelivery.Domain.Repositories;

/// <summary>
/// Асинхронный контракт репозитория заказов.
/// </summary>
public interface IOrderRepository : IRepository<Order, int>
{
}
