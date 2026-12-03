using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с блюдами
/// </summary>
public interface IDishRepository
{
    public Task<IReadOnlyList<Dish>> GetAllAsync();
    public Task<Dish?> GetByIdAsync(int id);
    public Task AddAsync(Dish dish);
    public Task UpdateAsync(Dish dish);
    public Task DeleteAsync(int id);
}