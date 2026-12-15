using FoodDelivery.Contracts.Analytics;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса аналитических запросов по заказам, ресторанам и клиентам.
/// </summary>
public interface IAnalyticsService
{
    public Task<IReadOnlyList<TopRestaurantDto>> GetTop5RestaurantsAsync(CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<MinDeliveryOrderDto>> GetOrdersWithMinDeliveryTimeAsync(CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<ClientSummaryDto>> GetClientsByRestaurantAsync(int restaurantId, CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<CategorySummaryDto>> GetCategorySummaryAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<TopSpenderDto>> GetTopSpendersAsync(CancellationToken cancellationToken = default);
}