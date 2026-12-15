using FoodDelivery.Contracts.Dishes;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса управления блюдами.
/// </summary>
public interface IDishService
{
    public Task<IReadOnlyList<DishDto>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<DishDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<DishDto> CreateAsync(DishCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task<bool> UpdateAsync(int id, DishCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}