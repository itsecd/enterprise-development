using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Contracts.DTOs.Analytics;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис аналитики заказов и ресторанов
/// </summary>
public class AnalyticsService(
    IRestaurantRepository restaurantRepository,
    IOrderRepository orderRepository) : IAnalyticsService
{
    /// <summary>
    /// Получает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    /// <returns>Коллекция ресторанов с количеством заказов</returns>
    public IEnumerable<TopRestaurantDto> GetTopRestaurants()
    {
        return CalculateTopRestaurants(orderRepository.GetAll());
    }

    /// <summary>
    /// Асинхронно получает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    /// <returns>Коллекция ресторанов с количеством заказов</returns>
    public async Task<List<TopRestaurantDto>> GetTopRestaurantsAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        return CalculateTopRestaurants(orders);
    }

    /// <summary>
    /// Получает все заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Коллекция самых быстрых заказов</returns>
    public IEnumerable<FastestOrderDto> GetFastestOrders()
    {
        return CalculateFastestOrders(orderRepository.GetAll());
    }

    /// <summary>
    /// Асинхронно получает все заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Коллекция самых быстрых заказов</returns>
    public async Task<List<FastestOrderDto>> GetFastestOrdersAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        return CalculateFastestOrders(orders);
    }

    /// <summary>
    /// Получает уникальных клиентов указанного ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Коллекция клиентов ресторана</returns>
    public IEnumerable<RestaurantClientDto> GetRestaurantClients(int restaurantId)
    {
        if (restaurantRepository.GetById(restaurantId) is null)
        {
            throw new KeyNotFoundException("Ресторан не найден");
        }

        return CalculateRestaurantClients(
            orderRepository.GetAll(),
            restaurantId);
    }

    /// <summary>
    /// Асинхронно получает уникальных клиентов указанного ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Коллекция клиентов ресторана</returns>
    public async Task<List<RestaurantClientDto>> GetRestaurantClientsAsync(
        int restaurantId)
    {
        var restaurant = await restaurantRepository.GetByIdAsync(restaurantId);

        if (restaurant is null)
        {
            throw new KeyNotFoundException("Ресторан не найден");
        }

        var orders = await orderRepository.GetAllAsync();

        return CalculateRestaurantClients(orders, restaurantId);
    }

    /// <summary>
    /// Получает статистику заказанных блюд по категориям за период
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Статистика категорий блюд</returns>
    public IEnumerable<CategoryStatisticsDto> GetCategoryStatistics(
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        ValidatePeriod(startDate, endDate);

        return CalculateCategoryStatistics(
            orderRepository.GetAll(),
            startDate,
            endDate);
    }

    /// <summary>
    /// Асинхронно получает статистику заказанных блюд по категориям за период
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Статистика категорий блюд</returns>
    public async Task<List<CategoryStatisticsDto>> GetCategoryStatisticsAsync(
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        ValidatePeriod(startDate, endDate);

        var orders = await orderRepository.GetAllAsync();

        return CalculateCategoryStatistics(
            orders,
            startDate,
            endDate);
    }

    /// <summary>
    /// Получает клиентов с наибольшей суммой заказов
    /// </summary>
    /// <returns>Коллекция клиентов с максимальной суммой заказов</returns>
    public IEnumerable<TopClientDto> GetTopClients()
    {
        return CalculateTopClients(orderRepository.GetAll());
    }

    /// <summary>
    /// Асинхронно получает клиентов с наибольшей суммой заказов
    /// </summary>
    /// <returns>Коллекция клиентов с максимальной суммой заказов</returns>
    public async Task<List<TopClientDto>> GetTopClientsAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        return CalculateTopClients(orders);
    }

    /// <summary>
    /// Рассчитывает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    private static List<TopRestaurantDto> CalculateTopRestaurants(
        IEnumerable<Order> orders)
    {
        return orders
            .GroupBy(order => order.RestaurantId)
            .Select(group => new TopRestaurantDto(
                group.Key,
                group.First().Restaurant?.Name ?? string.Empty,
                group.Count()))
            .OrderByDescending(item => item.OrderCount)
            .ThenBy(item => item.RestaurantId)
            .Take(5)
            .ToList();
    }

    /// <summary>
    /// Находит все заказы с минимальным временем доставки
    /// </summary>
    private static List<FastestOrderDto> CalculateFastestOrders(
        IEnumerable<Order> orders)
    {
        var orderList = orders.ToList();

        if (orderList.Count == 0)
        {
            return [];
        }

        var minTime = orderList.Min(order => order.DeliveryTime);

        return orderList
            .Where(order => order.DeliveryTime == minTime)
            .Select(order => new FastestOrderDto(
                order.Id,
                order.ClientId,
                order.RestaurantId,
                order.DeliveryTime))
            .ToList();
    }

    /// <summary>
    /// Находит уникальных клиентов указанного ресторана
    /// </summary>
    private static List<RestaurantClientDto> CalculateRestaurantClients(
        IEnumerable<Order> orders,
        int restaurantId)
    {
        return orders
            .Where(order => order.RestaurantId == restaurantId)
            .Where(order => order.Client is not null)
            .GroupBy(order => order.ClientId)
            .Select(group => new RestaurantClientDto(
                group.Key,
                group.First().Client!.FullName,
                group.First().Client!.PhoneNumber))
            .OrderBy(client => client.ClientId)
            .ToList();
    }

    /// <summary>
    /// Рассчитывает количество заказанных блюд по категориям за период
    /// </summary>
    private static List<CategoryStatisticsDto> CalculateCategoryStatistics(
        IEnumerable<Order> orders,
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        return orders
            .Where(order =>
                order.CreatedAt >= startDate &&
                order.CreatedAt <= endDate)
            .SelectMany(order => order.Dishes)
            .GroupBy(dish => dish.CategoryId)
            .Select(group => new CategoryStatisticsDto(
                group.Key,
                group.First().Category?.Name ?? string.Empty,
                group.Count()))
            .OrderByDescending(item => item.OrderCount)
            .ThenBy(item => item.CategoryId)
            .ToList();
    }

    /// <summary>
    /// Находит всех клиентов с максимальной суммой заказов
    /// </summary>
    private static List<TopClientDto> CalculateTopClients(
        IEnumerable<Order> orders)
    {
        var clients = orders
            .GroupBy(order => order.ClientId)
            .Select(group => new
            {
                ClientId = group.Key,
                FullName = group.First().Client?.FullName ?? string.Empty,
                TotalSpent = group.Sum(order => order.TotalAmount)
            })
            .ToList();

        if (clients.Count == 0)
        {
            return [];
        }

        var maxSpent = clients.Max(client => client.TotalSpent);

        return clients
            .Where(client => client.TotalSpent == maxSpent)
            .OrderBy(client => client.ClientId)
            .Select(client => new TopClientDto(
                client.ClientId,
                client.FullName,
                client.TotalSpent))
            .ToList();
    }

    /// <summary>
    /// Проверяет корректность периода аналитики
    /// </summary>
    private static void ValidatePeriod(
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "Начальная дата не может быть позже конечной");
        }
    }
}
