using EnterpriseDevelopment.Contracts.DTOs.Analytics;

namespace EnterpriseDevelopment.Application.Interfaces;

/// <summary>
/// Интерфейс сервиса для получения аналитических данных
/// о работе сервиса доставки еды
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Получает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    /// <returns>Коллекция ресторанов с количеством заказов</returns>
    IEnumerable<TopRestaurantDto> GetTopRestaurants();

    /// <summary>
    /// Асинхронно получает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    /// <returns>Коллекция ресторанов с количеством заказов</returns>
    Task<List<TopRestaurantDto>> GetTopRestaurantsAsync();

    /// <summary>
    /// Получает все заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Коллекция заказов с минимальным временем доставки</returns>
    IEnumerable<FastestOrderDto> GetFastestOrders();

    /// <summary>
    /// Асинхронно получает все заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Коллекция заказов с минимальным временем доставки</returns>
    Task<List<FastestOrderDto>> GetFastestOrdersAsync();

    /// <summary>
    /// Получает уникальных клиентов указанного ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Коллекция клиентов ресторана</returns>
    IEnumerable<RestaurantClientDto> GetRestaurantClients(int restaurantId);

    /// <summary>
    /// Асинхронно получает уникальных клиентов указанного ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Коллекция клиентов ресторана</returns>
    Task<List<RestaurantClientDto>> GetRestaurantClientsAsync(int restaurantId);

    /// <summary>
    /// Получает статистику заказанных блюд по категориям за период
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Коллекция категорий с количеством заказанных блюд</returns>
    IEnumerable<CategoryStatisticsDto> GetCategoryStatistics(
        DateTimeOffset startDate,
        DateTimeOffset endDate);

    /// <summary>
    /// Асинхронно получает статистику заказанных блюд по категориям за период
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Коллекция категорий с количеством заказанных блюд</returns>
    Task<List<CategoryStatisticsDto>> GetCategoryStatisticsAsync(
        DateTimeOffset startDate,
        DateTimeOffset endDate);

    /// <summary>
    /// Получает клиентов с наибольшей суммой заказов
    /// </summary>
    /// <returns>Коллекция клиентов с максимальной суммой заказов</returns>
    IEnumerable<TopClientDto> GetTopClients();

    /// <summary>
    /// Асинхронно получает клиентов с наибольшей суммой заказов
    /// </summary>
    /// <returns>Коллекция клиентов с максимальной суммой заказов</returns>
    Task<List<TopClientDto>> GetTopClientsAsync();
}
