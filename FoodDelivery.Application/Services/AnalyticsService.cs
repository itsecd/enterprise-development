using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис аналитических запросов службы доставки.
/// </summary>
/// <param name="analyticsRepository">Репозиторий аналитических запросов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="categoryRepository">Репозиторий категорий.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class AnalyticsService(
    IAnalyticsRepository analyticsRepository,
    IRestaurantRepository restaurantRepository,
    ICategoryRepository categoryRepository,
    IMapper mapper) : IAnalyticsService
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<int>> GetTop5RestaurantsAsync(CancellationToken ct = default)
        => analyticsRepository.GetTop5RestaurantIdsAsync(ct);

    /// <inheritdoc/>
    public Task<IReadOnlyList<int>> GetFastestOrdersAsync(CancellationToken ct = default)
        => analyticsRepository.GetFastestOrderIdsAsync(ct);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetCustomersByRestaurantAsync(int restaurantId, CancellationToken ct = default)
    {
        if (!await restaurantRepository.ExistsAsync(restaurantId, ct))
        {
            throw new KeyNotFoundException($"Restaurant with Id {restaurantId} not found");
        }

        return await analyticsRepository.GetCustomerIdsByRestaurantAsync(restaurantId, ct);
    }

    /// <inheritdoc/>
    public async Task<CategorySummaryDto> GetCategorySummaryAsync(
        int categoryId,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken ct = default)
    {
        if (periodStart > periodEnd)
        {
            throw new ArgumentException("Period start cannot be later than period end.");
        }

        if (!await categoryRepository.ExistsAsync(categoryId, ct))
        {
            throw new KeyNotFoundException($"Category with Id {categoryId} not found");
        }

        var (ordersCount, totalAmount) = await analyticsRepository.GetCategoryStatsAsync(
            categoryId,
            periodStart,
            periodEnd,
            ct);

        var averageAmount = ordersCount > 0 ? Math.Round(totalAmount / ordersCount, 2) : 0m;

        return mapper.Map<CategorySummaryDto>((categoryId, ordersCount, totalAmount, averageAmount));
    }

    /// <inheritdoc/>
    public async Task<TopCustomerDto> GetTopSpendingCustomerAsync(CancellationToken ct = default)
    {
        var top = await analyticsRepository.GetTopSpendingCustomerAsync(ct)
            ?? throw new KeyNotFoundException("No orders found to determine top spending customer");

        return mapper.Map<TopCustomerDto>(top);
    }
}
