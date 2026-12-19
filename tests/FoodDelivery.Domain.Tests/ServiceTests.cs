using FoodDelivery.Application;
using FoodDelivery.Contracts;
using FoodDelivery.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FoodDelivery.Domain.Tests;

/// <summary>
/// Проверки сервисов и репозиториев.
/// </summary>
public class ServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly FoodDeliveryDbContext _context;
    private static CancellationToken TestCancellation => TestContext.Current.CancellationToken;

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
        _context = new FoodDeliveryDbContext(new DbContextOptionsBuilder<FoodDeliveryDbContext>()
            .UseSqlite(_connection)
            .Options);
        var clients = new ClientRepository(_context);
        var restaurants = new RestaurantRepository(_context);
        var categories = new CategoryRepository(_context);
        var dishes = new DishRepository(_context);
        var orders = new OrderRepository(_context);
        var orderItems = new OrderItemRepository(_context);

        _orders = new OrderService(orders, clients, restaurants, orderItems);
        _items = new OrderItemService(orderItems, dishes, orders);
        _analytics = new AnalyticsService(clients, restaurants, categories, dishes, orders, orderItems);
        _clients = new ClientService(clients, orders);
        _dishes = new DishService(dishes, restaurants, categories, orderItems);
    }

    /// <inheritdoc />
    public async ValueTask InitializeAsync()
    {
        await _connection.OpenAsync(TestCancellation);
        await _context.Database.EnsureCreatedAsync(TestCancellation);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    /// <summary>
    /// Проверяет, что создание и удаление заказа отражаются в аналитике.
    /// </summary>
    [Fact]
    public async Task OrderChangesAreReflectedInAnalytics()
    {
        var order = new OrderCreateUpdateDto(2, 1, DateTimeOffset.Parse("2026-02-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-02-01T00:05:00Z"), 5900m);

        var created = await _orders.CreateAsync(order, TestCancellation);
        Assert.Equal(created.Id, Assert.Single(await _analytics.GetFastestOrdersAsync(TestCancellation)).Id);
        Assert.Equal(new[] { 1, 2 }, (await _analytics.GetTopClientsAsync(TestCancellation)).Select(client => client.ClientId));

        await _orders.DeleteAsync(created.Id, TestCancellation);
        Assert.Equal(new[] { 4, 16 }, (await _analytics.GetFastestOrdersAsync(TestCancellation)).Select(item => item.Id));
    }

    /// <summary>
    /// Проверяет защиту связанных сущностей и недопустимых ссылок.
    /// </summary>
    [Fact]
    public async Task ServicesRejectInvalidReferencesAndReferencedDeletion()
    {
        await Assert.ThrowsAsync<EntityConflictException>(() => _clients.DeleteAsync(1, TestCancellation));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _clients.GetByIdAsync(999, TestCancellation));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _dishes.CreateAsync(new DishCreateUpdateDto("Блюдо", 100, 100m, 999, 1), TestCancellation));
    }

    /// <summary>
    /// Проверяет аналитику при отсутствии заказов.
    /// </summary>
    [Fact]
    public async Task AnalyticsReturnEmptyResultsWhenThereAreNoOrders()
    {
        foreach (var item in await _items.GetAllAsync(TestCancellation)) await _items.DeleteAsync(item.Id, TestCancellation);
        foreach (var order in await _orders.GetAllAsync(TestCancellation)) await _orders.DeleteAsync(order.Id, TestCancellation);

        Assert.Empty(await _analytics.GetFastestOrdersAsync(TestCancellation));
        Assert.Empty(await _analytics.GetTopClientsAsync(TestCancellation));
        Assert.Empty(await _analytics.GetTopRestaurantsAsync(TestCancellation));
    }

    /// <summary>
    /// Проверяет статистику заказа с блюдами разных категорий.
    /// </summary>
    [Fact]
    public async Task CategoryStatisticsCountOrdersOnceInEachCategory()
    {
        var start = DateTimeOffset.Parse("2026-02-01T00:00:00Z");
        var end = DateTimeOffset.Parse("2026-05-01T00:00:00Z");

        var statistics = await _analytics.GetCategoryStatisticsAsync(start, end, TestCancellation);
        var pizza = Assert.Single(statistics, item => item.CategoryId == 1);
        var desserts = Assert.Single(statistics, item => item.CategoryId == 7);
        Assert.Equal(4, pizza.OrderCount);
        Assert.Equal(7300m, pizza.TotalOrderAmount);
        Assert.Equal(1, desserts.OrderCount);
        Assert.Equal(750m, desserts.TotalOrderAmount);
        await Assert.ThrowsAsync<ArgumentException>(() => _analytics.GetCategoryStatisticsAsync(end, start, TestCancellation));
    }
}
