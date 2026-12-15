using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с клиентами
/// </summary>
public interface ICustomerRepository
{
    public Task<IReadOnlyList<Customer>> GetAllAsync();
    public Task<Customer?> GetByIdAsync(int id);
    public Task AddAsync(Customer customer);
    public Task UpdateAsync(Customer customer);
    public Task DeleteAsync(int id);
}