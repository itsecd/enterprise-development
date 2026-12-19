using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IAnalyticsService
{
    Task<IReadOnlyList<RestaurantOrderCountDto>> GetTopRestaurantsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderDto>> GetFastestOrdersAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ClientDto>> GetRestaurantClientsAsync(int restaurantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryStatisticsDto>> GetCategoryStatisticsAsync(DateTimeOffset start, DateTimeOffset end, CancellationToken cancellationToken);

    Task<IReadOnlyList<ClientSpendingDto>> GetTopClientsAsync(CancellationToken cancellationToken);
}
