using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий аналитических запросов к базе данных.
/// </summary>
public interface IAnalyticsRepository
{
    /// <summary>
    /// Возвращает идентификаторы топ-5 ресторанов по количеству заказов.
    /// </summary>
    public Task<IReadOnlyList<int>> GetTop5RestaurantIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает идентификаторы заказов с минимальным временем доставки.
    /// </summary>
    public Task<IReadOnlyList<int>> GetFastestOrderIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает идентификаторы клиентов, заказывавших в указанном ресторане, отсортированные по ФИО.
    /// </summary>
    public Task<IReadOnlyList<int>> GetCustomerIdsByRestaurantAsync(int restaurantId, CancellationToken ct = default);

    /// <summary>
    /// Возвращает сводную статистику заказов по категории за период.
    /// </summary>
    public Task<(int OrdersCount, decimal TotalAmount)> GetCategoryStatsAsync(
        int categoryId,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken ct = default);

    /// <summary>
    /// Возвращает клиента с наибольшей суммой заказов и итоговую потраченную сумму.
    /// </summary>
    public Task<(Customer Customer, decimal TotalSpent)?> GetTopSpendingCustomerAsync(CancellationToken ct = default);
}
