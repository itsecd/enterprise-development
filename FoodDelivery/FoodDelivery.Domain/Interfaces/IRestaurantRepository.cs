using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с ресторанами
/// </summary>
public interface IRestaurantRepository
{
    public Task<IReadOnlyList<Restaurant>> GetAllAsync();
    public Task<Restaurant?> GetByIdAsync(int id);
    public Task AddAsync(Restaurant restaurant);
    public Task UpdateAsync(Restaurant restaurant);
    public Task DeleteAsync(int id);
}