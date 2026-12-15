using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Асинхронный контракт сервиса аналитических запросов службы доставки еды.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Асинхронно возвращает топ-5 ресторанов по количеству оформленных заказов.
    /// </summary>
    /// <returns>Список из не более чем 5 ресторанов с количеством заказов.</returns>
    public Task<IReadOnlyList<TopRestaurantDto>> GetTop5RestaurantsByOrderCountAsync();

    /// <summary>
    /// Асинхронно возвращает список заказов с минимальным временем доставки.
    /// </summary>
    /// <returns>Коллекция заказов с минимальной длительностью доставки.</returns>
    public Task<IReadOnlyList<OrderDto>> GetOrdersWithMinimumDeliveryTimeAsync();

    /// <summary>
    /// Асинхронно возвращает сведения обо всех клиентах, делавших заказы в указанном ресторане, упорядоченные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <returns>Упорядоченный по ФИО список клиентов ресторана.</returns>
    public Task<IReadOnlyList<ClientDto>> GetClientsByRestaurantAsync(int restaurantId);

    /// <summary>
    /// Асинхронно возвращает сводную информацию о заказах по каждой категории блюд за указанный период.
    /// </summary>
    /// <param name="startDate">Начало периода (включительно).</param>
    /// <param name="endDate">Конец периода (включительно).</param>
    /// <returns>Сводная статистика по категориям блюд за период.</returns>
    public Task<IReadOnlyList<CategorySummaryDto>> GetCategorySummaryForPeriodAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Асинхронно возвращает информацию о клиентах, потративших наибольшую сумму за всё время работы.
    /// </summary>
    /// <returns>Список клиентов с максимальной общей суммой заказов.</returns>
    public Task<IReadOnlyList<TopSpendingClientDto>> GetClientsWithHighestTotalSpendAsync();
}
