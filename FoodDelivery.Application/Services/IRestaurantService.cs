using FoodDelivery.Contracts.Restaurants;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса управления ресторанами.
/// </summary>
public interface IRestaurantService
{
    public Task<IReadOnlyList<RestaurantDto>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<RestaurantDto> CreateAsync(RestaurantCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task<bool> UpdateAsync(int id, RestaurantCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}