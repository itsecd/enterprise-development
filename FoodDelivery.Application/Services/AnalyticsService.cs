using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Dto.Analytics;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для выполнения аналитических запросов по данным службы доставки еды
/// </summary>
public class AnalyticsService(
    IRepository<DishCategory, int> categoryRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Order, int> orderRepository,
    IRepository<OrderItem, int> orderItemRepository) : IAnalyticsService
{
    /// <summary>
    /// Получение топ ресторанов по количеству заказов
    /// </summary>
    public async Task<IList<RestaurantOrderCountDto>> GetTopRestaurantsByOrderCount(int count = 5)
    {
        if (count <= 0)
        {
            throw new ArgumentException("Количество ресторанов должно быть положительным");
        }

        var orders = await orderRepository.ReadAll();
        var restaurants = await restaurantRepository.ReadAll();
        var restaurantNames = restaurants.ToDictionary(r => r.Id, r => r.Name);

        return [.. orders
            .GroupBy(order => order.RestaurantId)
            .Select(group =>
            {
                var name = group.First().Restaurant?.Name
                    ?? (restaurantNames.TryGetValue(group.Key, out var foundName) ? foundName : $"Ресторан #{group.Key}");

                return new RestaurantOrderCountDto
                {
                    RestaurantId = group.Key,
                    RestaurantName = name,
                    OrderCount = group.Count()
                };
            })
            .OrderByDescending(x => x.OrderCount)
            .ThenBy(x => x.RestaurantId)
            .Take(count)];
    }

    /// <summary>
    /// Получение списка заказов с минимальным временем доставки
    /// </summary>
    public async Task<IList<OrderDeliveryTimeDto>> GetOrdersWithMinDeliveryTime()
    {
        var orders = await orderRepository.ReadAll();
        var deliveredOrders = orders
            .Where(order => order.Status == OrderStatus.Delivered && order.DeliveredAt.HasValue)
            .ToList();

        if (deliveredOrders.Count == 0)
        {
            return [];
        }

        var minDeliveryDuration = deliveredOrders
            .Min(order => order.DeliveredAt!.Value - order.CreatedAt);

        return [.. deliveredOrders
            .Where(order => (order.DeliveredAt!.Value - order.CreatedAt) == minDeliveryDuration)
            .Select(order => new OrderDeliveryTimeDto
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                RestaurantId = order.RestaurantId,
                DeliveryDuration = order.DeliveredAt!.Value - order.CreatedAt
            })];
    }

    /// <summary>
    /// Получение списка клиентов ресторана, упорядоченного по ФИО
    /// </summary>
    public async Task<IList<CustomerDto>> GetCustomersByRestaurantOrderedByFullName(int restaurantId)
    {
        var orders = await orderRepository.ReadAll();

        return [.. orders
            .Where(order => order.RestaurantId == restaurantId && order.Customer != null)
            .Select(order => order.Customer!)
            .GroupBy(customer => customer.Id)
            .Select(group => group.First())
            .OrderBy(customer => customer.FullName)
            .Select(customer => customer.ToDto())];
    }

    /// <summary>
    /// Получение сводной информации о заказах по категориям за период
    /// </summary>
    public async Task<IList<CategoryOrderSummaryDto>> GetOrderSummaryByCategoryForPeriod(DateTime periodStart, DateTime periodEnd)
    {
        if (periodEnd < periodStart)
        {
            throw new ArgumentException("Дата окончания периода не может быть раньше даты начала");
        }

        var categories = await categoryRepository.ReadAll();
        var orders = await orderRepository.ReadAll();

        return [.. categories
            .Select(category =>
            {
                var ordersInPeriod = orders
                    .Where(order => order.CreatedAt >= periodStart && order.CreatedAt <= periodEnd
                                 && order.Items.Any(item => item.Dish != null && item.Dish.CategoryId == category.Id))
                    .ToList();

                var orderCount = ordersInPeriod.Count;
                var totalAmount = ordersInPeriod.Sum(order => order.Total);
                var averageAmount = orderCount > 0 ? Math.Round(ordersInPeriod.Average(order => order.Total), 2) : 0;

                return new CategoryOrderSummaryDto
                {
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    OrderCount = orderCount,
                    TotalAmount = totalAmount,
                    AverageAmount = averageAmount
                };
            })];
    }

    /// <summary>
    /// Получение информации о клиенте с наибольшей суммой заказов
    /// </summary>
    public async Task<CustomerSpendSummaryDto?> GetCustomerWithMaxSpendOnDelivery()
    {
        var orders = await orderRepository.ReadAll();

        return orders
            .Where(order => order.Customer != null)
            .GroupBy(order => order.Customer!.Id)
            .Select(group =>
            {
                var customer = group.First().Customer!;
                return new CustomerSpendSummaryDto
                {
                    CustomerId = customer.Id,
                    FullName = customer.FullName,
                    PhoneNumber = customer.PhoneNumber,
                    TotalSpent = group.Sum(order => order.Total)
                };
            })
            .OrderByDescending(x => x.TotalSpent)
            .FirstOrDefault();
    }

    /// <summary>
    /// Получение списка отмененных заказов
    /// </summary>
    public async Task<IList<OrderDto>> GetCancelledOrders()
    {
        var orders = await orderRepository.ReadAll();

        return [.. orders
            .Where(order => order.Status == OrderStatus.Cancelled)
            .Select(order => order.ToDto())];
    }

    /// <summary>
    /// Получение топ популярных блюд среди доставленных заказов
    /// </summary>
    public async Task<IList<DishPopularityDto>> GetTopMostOrderedDishesInDeliveredOrders(int count = 5)
    {
        if (count <= 0)
        {
            throw new ArgumentException("Количество блюд должно быть положительным");
        }

        var orderItems = await orderItemRepository.ReadAll();

        return [.. orderItems
            .Where(item => item.Order != null && item.Order.Status == OrderStatus.Delivered && item.Dish != null)
            .GroupBy(item => item.Dish!.Id)
            .Select(group =>
            {
                var dish = group.First().Dish!;
                return new DishPopularityDto
                {
                    DishId = dish.Id,
                    DishName = dish.Name,
                    TotalQuantity = group.Sum(item => item.Quantity)
                };
            })
            .OrderByDescending(dish => dish.TotalQuantity)
            .ThenBy(dish => dish.DishName)
            .Take(count)];
    }

    /// <summary>
    /// Получение списка заказов курьера за заданный период
    /// </summary>
    public async Task<IList<OrderDto>> GetCourierOrdersForPeriod(int courierId, DateTime from, DateTime to)
    {
        if (to < from)
        {
            throw new ArgumentException("Дата окончания периода не может быть раньше даты начала");
        }

        var orders = await orderRepository.ReadAll();

        return [.. orders
            .Where(order => order.CourierId == courierId && order.CreatedAt >= from && order.CreatedAt <= to)
            .OrderBy(order => order.CreatedAt)
            .Select(order => order.ToDto())];
    }

    /// <summary>
    /// Получение количества заказов по типам транспорта
    /// </summary>
    public async Task<IList<TransportOrderCountDto>> GetOrderCountByTransportType()
    {
        var orders = await orderRepository.ReadAll();

        return [.. orders
            .Where(order => order.Courier != null)
            .GroupBy(order => order.Courier!.Transport)
            .Select(group => new TransportOrderCountDto
            {
                Transport = group.Key,
                OrderCount = group.Count()
            })
            .OrderBy(x => x.Transport)];
    }
}
