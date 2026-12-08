using FoodDelivery.Application;
using FoodDelivery.Contracts;
using FoodDelivery.Infrastructure;
using Xunit;

namespace FoodDelivery.Domain.Tests;

/// <summary>
/// Проверки сервисов и репозиториев.
/// </summary>
public class ServiceTests
{
    private readonly OrderService _orders;
    private readonly OrderItemService _items;
    private readonly AnalyticsService _analytics;
    private readonly ClientService _clients;
    private readonly DishService _dishes;

    /// <summary>
    /// Создаёт сервисы с общими начальными данными для каждого теста.
    /// </summary>
    public ServiceTests()
    {
        var seed = new DataSeeder();
        var dataLock = new Lock();
        var clients = new ClientRepository(seed);
        var restaurants = new RestaurantRepository(seed);
        var categories = new CategoryRepository(seed);
        var dishes = new DishRepository(seed);
        var orders = new OrderRepository(seed);
        var orderItems = new OrderItemRepository(seed);

        _orders = new OrderService(orders, clients, restaurants, orderItems, dataLock);
        _items = new OrderItemService(orderItems, dishes, orders, dataLock);
        _analytics = new AnalyticsService(clients, restaurants, categories, dishes, orders, orderItems, dataLock);
        _clients = new ClientService(clients, orders, dataLock);
        _dishes = new DishService(dishes, restaurants, categories, orderItems, dataLock);
    }

    /// <summary>
    /// Проверяет, что создание и удаление заказа отражаются в аналитике.
    /// </summary>
    [Fact]
    public void OrderChangesAreReflectedInAnalytics()
    {
        var order = new OrderDto(0, 2, 1, DateTimeOffset.Parse("2026-02-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-02-01T00:05:00Z"), 5900m);

        var created = _orders.Create(order);
        Assert.Equal(created.Id, Assert.Single(_analytics.GetFastestOrders()).Id);
        Assert.Equal(new[] { 1, 2 }, _analytics.GetTopClients().Select(client => client.ClientId));

        _orders.Delete(created.Id);
        Assert.Equal(new[] { 4, 16 }, _analytics.GetFastestOrders().Select(item => item.Id));
    }

    /// <summary>
    /// Проверяет защиту связанных сущностей и недопустимых ссылок.
    /// </summary>
    [Fact]
    public void ServicesRejectInvalidReferencesAndReferencedDeletion()
    {
        Assert.Throws<EntityConflictException>(() => _clients.Delete(1));
        Assert.Throws<EntityNotFoundException>(() => _clients.GetById(999));
        Assert.Throws<ArgumentException>(() => _dishes.Create(new DishDto(0, "Блюдо", 100, 100m, 999, 1)));
    }

    /// <summary>
    /// Проверяет аналитику при отсутствии заказов.
    /// </summary>
    [Fact]
    public void AnalyticsReturnEmptyResultsWhenThereAreNoOrders()
    {
        foreach (var item in _items.GetAll()) _items.Delete(item.Id);
        foreach (var order in _orders.GetAll()) _orders.Delete(order.Id);

        Assert.Empty(_analytics.GetFastestOrders());
        Assert.Empty(_analytics.GetTopClients());
        Assert.Empty(_analytics.GetTopRestaurants());
    }

    /// <summary>
    /// Проверяет статистику заказа с блюдами разных категорий.
    /// </summary>
    [Fact]
    public void CategoryStatisticsCountOrdersOnceInEachCategory()
    {
        var start = DateTimeOffset.Parse("2026-02-01T00:00:00Z");
        var end = DateTimeOffset.Parse("2026-05-01T00:00:00Z");

        var statistics = _analytics.GetCategoryStatistics(start, end);
        var pizza = Assert.Single(statistics, item => item.CategoryId == 1);
        var desserts = Assert.Single(statistics, item => item.CategoryId == 7);
        Assert.Equal(4, pizza.OrderCount);
        Assert.Equal(7300m, pizza.TotalOrderAmount);
        Assert.Equal(1, desserts.OrderCount);
        Assert.Equal(750m, desserts.TotalOrderAmount);
        Assert.Throws<ArgumentException>(() => _analytics.GetCategoryStatistics(end, start));
    }
}
