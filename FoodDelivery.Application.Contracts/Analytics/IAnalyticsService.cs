namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Контракт сервиса аналитических запросов службы доставки.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Возвращает идентификаторы топ-5 ресторанов по количеству заказов.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список идентификаторов топ-5 ресторанов.</returns>
    public Task<IReadOnlyList<int>> GetTop5RestaurantsAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает идентификаторы заказов с минимальным временем доставки.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список идентификаторов самых быстрых заказов.</returns>
    public Task<IReadOnlyList<int>> GetFastestOrdersAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает идентификаторы клиентов, заказывавших в указанном ресторане, отсортированные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список идентификаторов клиентов, отсортированный по ФИО.</returns>
    public Task<IReadOnlyList<int>> GetCustomersByRestaurantAsync(int restaurantId, CancellationToken ct = default);

    /// <summary>
    /// Возвращает сводную информацию по категории блюд за указанный период.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории блюд.</param>
    /// <param name="periodStart">Начало периода.</param>
    /// <param name="periodEnd">Окончание периода.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Сводная статистика заказов по категории за период.</returns>
    public Task<CategorySummaryDto> GetCategorySummaryAsync(
        int categoryId,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken ct = default);

    /// <summary>
    /// Возвращает клиента, потратившего наибольшую сумму за всё время.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Информация о клиенте с наибольшей суммой заказов.</returns>
    public Task<TopCustomerDto> GetTopSpendingCustomerAsync(CancellationToken ct = default);
}
