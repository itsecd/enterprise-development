using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Формирует аналитику по заказам, клиентам, ресторанам и категориям блюд
/// </summary>
/// <param name="customerRepository">Репозиторий клиентов</param>
/// <param name="restaurantRepository">Репозиторий ресторанов</param>
/// <param name="categoryRepository">Репозиторий категорий блюд</param>
/// <param name="dishRepository">Репозиторий блюд</param>
/// <param name="orderRepository">Репозиторий заказов</param>
public sealed class AnalyticsService(
    ICustomerRepository customerRepository,
    IRestaurantRepository restaurantRepository,
    IDishCategoryRepository categoryRepository,
    IDishRepository dishRepository,
    IOrderRepository orderRepository) : IAnalyticsService
{
    /// <summary>
    /// Возвращает пять ресторанов с наибольшим числом заказов
    /// </summary>
    /// <returns>Список топ-5 ресторанов по количеству заказов</returns>
    public async Task<IReadOnlyList<TopRestaurantDto>> GetTopFiveRestaurantsByOrderCountAsync()
    {
        var restaurants = await restaurantRepository.GetAllAsync();
        var orders = await orderRepository.GetAllAsync();

        return restaurants
            .Select(r => new TopRestaurantDto(r.Id, r.Name, orders.Count(o => o.RestaurantId == r.Id)))
            .OrderByDescending(x => x.OrderCount)
            .ThenBy(x => x.RestaurantId)
            .Take(5)
            .ToList();
    }

    /// <summary>
    /// Находит заказы, доставленные за наименьшее время
    /// </summary>
    /// <returns>Минимальная длительность доставки и список заказов с таким временем</returns>
    public async Task<(TimeSpan MinDuration, IReadOnlyList<OrderDto> Orders)> GetOrdersWithMinDeliveryTimeAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        if (orders.Count == 0)
            return (TimeSpan.Zero, []);

        var minDuration = orders.Min(o => o.DeliveryTime - o.OrderTime);

        var fastOrders = orders
            .Where(o => (o.DeliveryTime - o.OrderTime) == minDuration)
            .OrderBy(o => o.Id)
            .Select(o => new OrderDto(
                o.Id,
                o.CustomerId,
                o.RestaurantId,
                o.CourierId,
                o.DeliveryAddress,
                o.OrderTime,
                o.DeliveryTime,
                o.TotalAmount,
                o.Status,
                o.PaymentMethod,
                o.Comment))
            .ToList();

        return (minDuration, fastOrders);
    }

    /// <summary>
    /// Возвращает уникальных клиентов указанного ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Список клиентов ресторана</returns>
    public async Task<IReadOnlyList<CustomerDto>> GetCustomersByRestaurantOrderedByNameAsync(int restaurantId)
    {
        var customers = (await customerRepository.GetAllAsync()).ToDictionary(c => c.Id);
        var orders = await orderRepository.GetAllAsync();

        return orders
            .Where(o => o.RestaurantId == restaurantId && customers.ContainsKey(o.CustomerId))
            .Select(o => customers[o.CustomerId])
            .DistinctBy(c => c.Id)
            .OrderBy(c => c.Name)
            .Select(c => new CustomerDto(c.Id, c.Name, c.Phone, c.DeliveryAddress))
            .ToList();
    }

    /// <summary>
    /// Рассчитывает количество, средний чек и сумму заказов по категориям блюд за выбранный период
    /// </summary>
    /// <param name="startDate">Начало периода</param>
    /// <param name="endDate">Конец периода</param>
    /// <returns>Статистика по категориям блюд</returns>
    public async Task<IReadOnlyList<CategoryOrderSummaryDto>> GetOrderSummaryByCategoryForPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        var orders = (await orderRepository.GetAllAsync())
            .Where(o => o.OrderTime >= startDate && o.OrderTime <= endDate)
            .ToList();
        var dishes = await dishRepository.GetAllAsync();
        var categories = (await categoryRepository.GetAllAsync()).ToDictionary(c => c.Id);

        return orders
            .SelectMany(order => dishes
                .Where(d => d.RestaurantId == order.RestaurantId && categories.ContainsKey(d.CategoryId))
                .Select(d => categories[d.CategoryId].Name)
                .Distinct()
                .Select(categoryName => new { Order = order, CategoryName = categoryName }))
            .GroupBy(x => x.CategoryName)
            .Select(g => new CategoryOrderSummaryDto(
                g.Key,
                g.Count(),
                g.Average(x => x.Order.TotalAmount),
                g.Sum(x => x.Order.TotalAmount)))
            .OrderBy(x => x.CategoryName)
            .ToList();
    }

    /// <summary>
    /// Определяет клиента с наибольшей потраченной суммой
    /// </summary>
    /// <returns>Клиент с максимальными суммой</returns>
    public async Task<TopCustomerDto?> GetCustomerWithMaxTotalSpentAsync()
    {
        var customers = (await customerRepository.GetAllAsync()).ToDictionary(c => c.Id);
        var orders = await orderRepository.GetAllAsync();

        return orders
            .Where(o => customers.ContainsKey(o.CustomerId))
            .GroupBy(o => o.CustomerId)
            .Select(g => new TopCustomerDto(g.Key, customers[g.Key].Name, g.Sum(o => o.TotalAmount)))
            .OrderByDescending(x => x.TotalSpent)
            .ThenBy(x => x.CustomerId)
            .FirstOrDefault();
    }
}