using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Контракт сервиса аналитических запросов службы доставки еды.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Возвращает топ-5 ресторанов по количеству оформленных заказов.
    /// </summary>
    /// <returns>Список из не более чем 5 ресторанов с количеством заказов.</returns>
    public IReadOnlyList<TopRestaurantDto> GetTop5RestaurantsByOrderCount();

    /// <summary>
    /// Возвращает список заказов с минимальным временем доставки.
    /// </summary>
    /// <returns>Коллекция заказов с минимальной длительностью доставки.</returns>
    public IReadOnlyList<OrderDto> GetOrdersWithMinimumDeliveryTime();

    /// <summary>
    /// Возвращает сведения обо всех клиентах, делавших заказы в указанном ресторане, упорядоченные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <returns>Упорядоченный по ФИО список клиентов ресторана.</returns>
    public IReadOnlyList<ClientDto> GetClientsByRestaurant(int restaurantId);

    /// <summary>
    /// Возвращает сводную информацию о заказах по каждой категории блюд за указанный период.
    /// </summary>
    /// <param name="startDate">Начало периода (включительно).</param>
    /// <param name="endDate">Конец периода (включительно).</param>
    /// <returns>Сводная статистика по категориям блюд за период.</returns>
    public IReadOnlyList<CategorySummaryDto> GetCategorySummaryForPeriod(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Возвращает информацию о клиентах, потративших наибольшую сумму за всё время работы.
    /// </summary>
    /// <returns>Список клиентов с максимальной общей суммой заказов.</returns>
    public IReadOnlyList<TopSpendingClientDto> GetClientsWithHighestTotalSpend();
}
