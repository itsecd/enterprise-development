using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IRestaurantService
{
    Task<IReadOnlyList<RestaurantDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<RestaurantDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<RestaurantDto> CreateAsync(RestaurantCreateUpdateDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, RestaurantCreateUpdateDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
