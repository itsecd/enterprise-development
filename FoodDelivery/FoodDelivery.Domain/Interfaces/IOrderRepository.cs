using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с заказами
/// </summary>
public interface IOrderRepository
{
    public Task<IReadOnlyList<Order>> GetAllAsync();
    public Task<Order?> GetByIdAsync(int id);
    public Task AddAsync(Order order);
    public Task UpdateAsync(Order order);
    public Task DeleteAsync(int id);
}