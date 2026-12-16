using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Dto.Analytics;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Служба для выполнения аналитических запросов по данным службы доставки еды
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Вывести топ 5 ресторанов по количеству заказов
    /// </summary>
    public Task<IList<RestaurantOrderCountDto>> GetTopRestaurantsByOrderCount(int count = 5);

    /// <summary>
    /// Вывести список заказов с минимальным временем доставки
    /// </summary>
    public Task<IList<OrderDeliveryTimeDto>> GetOrdersWithMinDeliveryTime();

    /// <summary>
    /// Вывести сведения обо всех клиентах, заказывавших блюда в выбранном ресторане, упорядочить по ФИО
    /// </summary>
    public Task<IList<CustomerDto>> GetCustomersByRestaurantOrderedByFullName(int restaurantId);

    /// <summary>
    /// Вывести сводную информацию о заказах по каждой категории блюд за указанный период
    /// </summary>
    public Task<IList<CategoryOrderSummaryDto>> GetOrderSummaryByCategoryForPeriod(DateTime periodStart, DateTime periodEnd);

    /// <summary>
    /// Вывести информацию о клиенте, который потратил на доставку наибольшую сумму за все время работы приложения
    /// </summary>
    public Task<CustomerSpendSummaryDto?> GetCustomerWithMaxSpendOnDelivery();

    /// <summary>
    /// Поиск отмененных заказов
    /// </summary>
    public Task<IList<OrderDto>> GetCancelledOrders();

    /// <summary>
    /// Вывод топ популярных блюд среди доставленных заказов
    /// </summary>
    public Task<IList<DishPopularityDto>> GetTopMostOrderedDishesInDeliveredOrders(int count = 5);

    /// <summary>
    /// Вывод информации о заказах курьера за заданный период
    /// </summary>
    public Task<IList<OrderDto>> GetCourierOrdersForPeriod(int courierId, DateTime from, DateTime to);

    /// <summary>
    /// Вывести количество заказов, доставляемых каждым типом транспорта
    /// </summary>
    public Task<IList<TransportOrderCountDto>> GetOrderCountByTransportType();
}
