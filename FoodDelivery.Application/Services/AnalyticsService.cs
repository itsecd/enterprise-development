using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис аналитических запросов службы доставки еды.
/// </summary>
/// <param name="orderRepository">Репозиторий заказов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="categoryRepository">Репозиторий категорий.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class AnalyticsService(
    IOrderRepository orderRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Category, int> categoryRepository,
    IMapper mapper) : IAnalyticsService
{
    /// <inheritdoc />
    public IReadOnlyList<TopRestaurantDto> GetTop5RestaurantsByOrderCount()
    {
        var orders = orderRepository.GetAll();

        var topRestaurants = orders
            .GroupBy(order => order.RestaurantId)
            .Select(group => (
                Restaurant: group.First().Restaurant,
                OrderCount: group.Count()))
            .OrderByDescending(item => item.OrderCount)
            .Take(5)
            .Select(item => mapper.Map<TopRestaurantDto>(item))
            .ToList();

        return topRestaurants;
    }

    /// <inheritdoc />
    public IReadOnlyList<OrderDto> GetOrdersWithMinimumDeliveryTime()
    {
        var deliveredOrders = orderRepository.GetAll()
            .Where(order => order.DeliveredAt.HasValue)
            .ToList();

        if (deliveredOrders.Count == 0)
        {
            return [];
        }

        var minDuration = deliveredOrders
            .Min(order => (order.DeliveredAt!.Value - order.CookedAt).TotalMinutes);

        var fastestOrders = deliveredOrders
            .Where(order => Math.Abs((order.DeliveredAt!.Value - order.CookedAt).TotalMinutes - minDuration) < 0.01)
            .ToList();

        return mapper.Map<List<OrderDto>>(fastestOrders);
    }

    /// <inheritdoc />
    public IReadOnlyList<ClientDto> GetClientsByRestaurant(int restaurantId)
    {
        if (restaurantRepository.GetById(restaurantId) is null)
        {
            throw new KeyNotFoundException($"Ресторан с идентификатором {restaurantId} не найден.");
        }

        var orderedClients = orderRepository.GetAll()
            .Where(order => order.RestaurantId == restaurantId)
            .Select(order => order.Client)
            .DistinctBy(client => client.Id)
            .OrderBy(client => client.FullName)
            .ToList();

        return mapper.Map<List<ClientDto>>(orderedClients);
    }

    /// <inheritdoc />
    public IReadOnlyList<CategorySummaryDto> GetCategorySummaryForPeriod(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException("Дата начала периода не может быть позже даты окончания.", nameof(startDate));
        }

        var categories = categoryRepository.GetAll().ToDictionary(category => category.Id);
        var orders = orderRepository.GetAll();

        var report = orders
            .Where(order => order.CookedAt >= startDate && order.CookedAt <= endDate)
            .SelectMany(order => order.Items.Select(item => (Order: order, Item: item)))
            .GroupBy(entry => entry.Item.Dish.CategoryId)
            .Select(group =>
            {
                var orderCount = group.Select(entry => entry.Order.Id).Distinct().Count();
                var totalCategorySum = group.Sum(entry => entry.Item.Dish.Price * entry.Item.Quantity);
                var averageCategoryAmount = totalCategorySum / orderCount;
                var categoryName = categories.TryGetValue(group.Key, out var category)
                    ? category.Name
                    : group.First().Item.Dish.Category.Name;

                return (
                    CategoryId: group.Key,
                    CategoryName: categoryName,
                    OrderCount: orderCount,
                    TotalCategorySum: totalCategorySum,
                    AverageCategoryAmount: averageCategoryAmount);
            })
            .Select(item => mapper.Map<CategorySummaryDto>(item))
            .ToList();

        return report;
    }

    /// <inheritdoc />
    public IReadOnlyList<TopSpendingClientDto> GetClientsWithHighestTotalSpend()
    {
        var orders = orderRepository.GetAll();
        if (orders.Count == 0)
        {
            return [];
        }

        var clientSpends = orders
            .GroupBy(order => order.ClientId)
            .Select(group => (
                Client: group.First().Client,
                TotalSpent: group.Sum(order => order.TotalAmount)))
            .ToList();

        var maxTotalSpent = clientSpends.Max(item => item.TotalSpent);

        var topSpenders = clientSpends
            .Where(item => item.TotalSpent == maxTotalSpent)
            .Select(item => mapper.Map<TopSpendingClientDto>(item))
            .ToList();

        return topSpenders;
    }
}
