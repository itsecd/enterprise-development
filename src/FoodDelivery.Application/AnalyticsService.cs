using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

/// <summary>Аналитические запросы службы доставки.</summary>
public class AnalyticsService(IFoodDeliveryRepository repository)
{
    /// <summary>Возвращает пять ресторанов с наибольшим количеством заказов.</summary>
    public IReadOnlyList<RestaurantOrderCountDto> GetTopRestaurants()
    {
        lock (repository.SyncRoot)
        {
            return repository.Orders.GetAll()
                .GroupBy(order => order.RestaurantId)
                .Select(group => new RestaurantOrderCountDto(group.Key, group.Count()))
                .OrderByDescending(item => item.OrderCount)
                .ThenBy(item => item.RestaurantId)
                .Take(5).ToArray();
        }
    }

    /// <summary>Возвращает все заказы с минимальным временем доставки.</summary>
    public IReadOnlyList<OrderDto> GetFastestOrders()
    {
        lock (repository.SyncRoot)
        {
            var orders = repository.Orders.GetAll();
            if (orders.Count == 0) return [];
            var minimum = orders.Min(order => order.DeliveryTime);
            return orders.Where(order => order.DeliveryTime == minimum)
                .OrderBy(order => order.Id)
                .Select(order => new OrderDto(order.Id, order.ClientId, order.RestaurantId, order.CreatedAt, order.DeliveredAt, order.TotalAmount))
                .ToArray();
        }
    }

    /// <summary>Возвращает уникальных клиентов ресторана по алфавиту.</summary>
    public IReadOnlyList<ClientDto> GetRestaurantClients(int restaurantId)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Restaurants.GetById(restaurantId) is null)
                throw new EntityNotFoundException("Ресторан не найден.");

            var clientIds = repository.Orders.GetAll().Where(order => order.RestaurantId == restaurantId)
                .Select(order => order.ClientId).ToHashSet();
            return repository.Clients.GetAll().Where(client => clientIds.Contains(client.Id))
                .OrderBy(client => client.FullName)
                .Select(client => new ClientDto(client.Id, client.FullName, client.PhoneNumber, client.DeliveryAddress))
                .ToArray();
        }
    }

    /// <summary>Возвращает статистику по категориям за период.</summary>
    public IReadOnlyList<CategoryStatisticsDto> GetCategoryStatistics(DateTimeOffset start, DateTimeOffset end)
    {
        if (start >= end) throw new ArgumentException("Начало периода должно быть раньше конца.");
        lock (repository.SyncRoot)
        {
            var orders = repository.Orders.GetAll();
            var dishes = repository.Dishes.GetAll();
            var categories = repository.Categories.GetAll();
            var categoryOrders = from item in repository.OrderItems.GetAll()
                                 join order in orders on item.OrderId equals order.Id
                                 join dish in dishes on item.DishId equals dish.Id
                                 join category in categories on dish.CategoryId equals category.Id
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

    /// <summary>Возвращает клиентов с максимальной суммой заказов.</summary>
    public IReadOnlyList<ClientSpendingDto> GetTopClients()
    {
        lock (repository.SyncRoot)
        {
            var spending = repository.Orders.GetAll().GroupBy(order => order.ClientId)
                .Select(group => new ClientSpendingDto(group.Key, group.Sum(order => order.TotalAmount))).ToArray();
            if (spending.Length == 0) return [];
            var maximum = spending.Max(item => item.TotalSpent);
            return spending.Where(item => item.TotalSpent == maximum).OrderBy(item => item.ClientId).ToArray();
        }
    }
}
