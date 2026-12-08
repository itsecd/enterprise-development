using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Аналитические запросы службы доставки.
/// </summary>
/// <param name="clients">Репозиторий клиентов.</param>
/// <param name="restaurants">Репозиторий ресторанов.</param>
/// <param name="categories">Репозиторий категорий блюд.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="orders">Репозиторий заказов.</param>
/// <param name="orderItems">Репозиторий позиций заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class AnalyticsService(
    IRepository<Client> clients,
    IRepository<Restaurant> restaurants,
    IRepository<DishCategory> categories,
    IRepository<Dish> dishes,
    IRepository<Order> orders,
    IRepository<OrderItem> orderItems,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает пять ресторанов с наибольшим количеством заказов.
    /// </summary>
    public IReadOnlyList<RestaurantOrderCountDto> GetTopRestaurants()
    {
        lock (dataLock)
        {
            return orders.GetAll()
                .GroupBy(order => order.RestaurantId)
                .Select(group => new RestaurantOrderCountDto(group.Key, group.Count()))
                .OrderByDescending(item => item.OrderCount)
                .ThenBy(item => item.RestaurantId)
                .Take(5).ToArray();
        }
    }

    /// <summary>
    /// Возвращает все заказы с минимальным временем доставки.
    /// </summary>
    public IReadOnlyList<OrderDto> GetFastestOrders()
    {
        lock (dataLock)
        {
            var allOrders = orders.GetAll();
            if (allOrders.Count == 0) return [];
            var minimum = allOrders.Min(order => order.DeliveryTime);
            return allOrders.Where(order => order.DeliveryTime == minimum)
                .OrderBy(order => order.Id)
                .Select(order => new OrderDto(order.Id, order.ClientId, order.RestaurantId, order.CreatedAt, order.DeliveredAt, order.TotalAmount))
                .ToArray();
        }
    }

    /// <summary>
    /// Возвращает уникальных клиентов ресторана <paramref name="restaurantId"/> по алфавиту.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    public IReadOnlyList<ClientDto> GetRestaurantClients(int restaurantId)
    {
        lock (dataLock)
        {
            if (restaurants.GetById(restaurantId) is null)
                throw new EntityNotFoundException("Ресторан не найден.");

            var clientIds = orders.GetAll().Where(order => order.RestaurantId == restaurantId)
                .Select(order => order.ClientId).ToHashSet();
            return clients.GetAll().Where(client => clientIds.Contains(client.Id))
                .OrderBy(client => client.FullName)
                .Select(client => new ClientDto(client.Id, client.FullName, client.PhoneNumber, client.DeliveryAddress))
                .ToArray();
        }
    }

    /// <summary>
    /// Возвращает статистику по категориям за период от <paramref name="start"/> до <paramref name="end"/>.
    /// </summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="end">Конец периода исключительно.</param>
    public IReadOnlyList<CategoryStatisticsDto> GetCategoryStatistics(DateTimeOffset start, DateTimeOffset end)
    {
        if (start >= end) throw new ArgumentException("Начало периода должно быть раньше конца.");
        lock (dataLock)
        {
            var allOrders = orders.GetAll();
            var allDishes = dishes.GetAll();
            var allCategories = categories.GetAll();
            var categoryOrders = from item in orderItems.GetAll()
                                 join order in allOrders on item.OrderId equals order.Id
                                 join dish in allDishes on item.DishId equals dish.Id
                                 join category in allCategories on dish.CategoryId equals category.Id
                                 where order.CreatedAt >= start && order.CreatedAt < end
                                 group order by new { category.Id, category.Name };
            return categoryOrders.Select(group =>
            {
                var uniqueOrders = group.DistinctBy(order => order.Id).ToArray();
                return new CategoryStatisticsDto(group.Key.Id, group.Key.Name, uniqueOrders.Length,
                    uniqueOrders.Average(order => order.TotalAmount), uniqueOrders.Sum(order => order.TotalAmount));
            }).OrderBy(item => item.CategoryId).ToArray();
        }
    }

    /// <summary>
    /// Возвращает клиентов с максимальной суммой заказов.
    /// </summary>
    public IReadOnlyList<ClientSpendingDto> GetTopClients()
    {
        lock (dataLock)
        {
            var spending = orders.GetAll().GroupBy(order => order.ClientId)
                .Select(group => new ClientSpendingDto(group.Key, group.Sum(order => order.TotalAmount))).ToArray();
            if (spending.Length == 0) return [];
            var maximum = spending.Max(item => item.TotalSpent);
            return spending.Where(item => item.TotalSpent == maximum).OrderBy(item => item.ClientId).ToArray();
        }
    }
}
