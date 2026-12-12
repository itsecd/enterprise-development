using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс аналитики службы доставки
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Получить топ-5 ресторанов по количеству заказов
    /// </summary>
    /// <returns>Список из 5 ресторанов</returns>
    public Task<IReadOnlyList<TopRestaurantDto>> GetTopFiveRestaurantsByOrderCountAsync();

    /// <summary>
    /// Получить заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Кортеж из минимальной длительности доставки и списка заказов</returns>
    public Task<(TimeSpan MinDuration, IReadOnlyList<OrderDto> Orders)> GetOrdersWithMinDeliveryTimeAsync();

    /// <summary>
    /// Получить клиентов заданного ресторана, отсортированных по имени
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Список клиентов ресторана</returns>
    public Task<IReadOnlyList<CustomerDto>> GetCustomersByRestaurantOrderedByNameAsync(int restaurantId);

    /// <summary>
    /// Получить информацию по заказам категорий блюд за период
    /// </summary>
    /// <param name="startDate">Начало периода</param>
    /// <param name="endDate">Конец периода</param>
    /// <returns>Статистика заказов по каждой категории блюд</returns>
    public Task<IReadOnlyList<CategoryOrderSummaryDto>> GetOrderSummaryByCategoryForPeriodAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Получить клиента с максимальной общей суммой заказов
    /// </summary>
    /// <returns>Данные клиента с наибольшими тратами</returns>
    public Task<TopCustomerDto?> GetCustomerWithMaxTotalSpentAsync();
}