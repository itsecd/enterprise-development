using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с курьерами
/// </summary>
public interface ICourierRepository
{
    public Task<IReadOnlyList<Courier>> GetAllAsync();
    public Task<Courier?> GetByIdAsync(int id);
    public Task AddAsync(Courier courier);
    public Task UpdateAsync(Courier courier);
    public Task DeleteAsync(int id);
}