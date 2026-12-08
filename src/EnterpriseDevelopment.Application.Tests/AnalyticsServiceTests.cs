using EnterpriseDevelopment.Application.Services;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты аналитических методов сервиса доставки еды
/// </summary>
public class AnalyticsServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly AnalyticsService _service;

    /// <summary>
    /// Создаёт сервис аналитики с тестовыми данными
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public AnalyticsServiceTests(TestRepositoriesFixture fixture)
    {
        var repositories = fixture.CreateRepositories();

        _service = new AnalyticsService(
            repositories.Restaurants,
            repositories.Orders);
    }

    /// <summary>
    /// Проверяет получение пяти ресторанов с сортировкой по количеству заказов
    /// </summary>
    [Fact]
    public async Task GetTopRestaurants_ReturnsFiveRestaurantsInDescendingOrder()
    {
        var result = await _service.GetTopRestaurantsAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(5, result.Count);

        Assert.Equal(
            result.OrderByDescending(r => r.OrderCount).Select(r => r.RestaurantId),
            result.Select(r => r.RestaurantId));

        Assert.Equal(1, result[0].RestaurantId);
        Assert.Equal(4, result[0].OrderCount);
    }

    /// <summary>
    /// Проверяет получение всех заказов с минимальным временем доставки
    /// </summary>
    [Fact]
    public async Task GetFastestOrders_ReturnsAllOrdersWithMinimumDeliveryTime()
    {
        var result = await _service.GetFastestOrdersAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(2, result.Count);

        Assert.Contains(result, o => o.OrderId == 8);
        Assert.Contains(result, o => o.OrderId == 10);

        Assert.All(result, o =>
            Assert.Equal(TimeSpan.FromMinutes(15), o.DeliveryTime));
    }

    /// <summary>
    /// Проверяет получение уникальных клиентов ресторана
    /// </summary>
    [Fact]
    public async Task GetRestaurantClients_ReturnsUniqueClients()
    {
        var result = await _service.GetRestaurantClientsAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(3, result.Count);

        Assert.Equal(
            result.Count,
            result.Select(c => c.ClientId).Distinct().Count());
    }

    /// <summary>
    /// Проверяет статистику категорий блюд за выбранный период
    /// </summary>
    [Fact]
    public async Task GetCategoryStatistics_ReturnsCategoriesForSelectedPeriod()
    {
        var startDate = new DateTimeOffset(
            2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var endDate = new DateTimeOffset(
            2026, 12, 31, 23, 59, 59, TimeSpan.Zero);

        var result = await _service.GetCategoryStatisticsAsync(
            startDate, endDate,
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(5, result.Count);

        var pizza = Assert.Single(result, c => c.CategoryId == 1);
        Assert.Equal(10, pizza.OrderCount);
    }

    /// <summary>
    /// Проверяет определение клиента с максимальной суммой заказов
    /// </summary>
    [Fact]
    public async Task GetTopClients_ReturnsClientWithHighestSpending()
    {
        var result = await _service.GetTopClientsAsync(cancellationToken: TestContext.Current.CancellationToken);

        var client = Assert.Single(result);

        Assert.Equal(1, client.ClientId);
        Assert.Equal(5390m, client.TotalSpent);
    }

    /// <summary>
    /// Проверяет ошибку при запросе клиентов несуществующего ресторана
    /// </summary>
    [Fact]
    public async Task GetRestaurantClients_UnknownRestaurant_ThrowsKeyNotFoundException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.GetRestaurantClientsAsync(999, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет отсутствие статистики за период без заказов
    /// </summary>
    [Fact]
    public async Task GetCategoryStatistics_FuturePeriod_ReturnsEmptyCollection()
    {
        var startDate = new DateTimeOffset(
            2099, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var endDate = new DateTimeOffset(
            2099, 12, 31, 23, 59, 59, TimeSpan.Zero);

        var result = await _service.GetCategoryStatisticsAsync(
            startDate, endDate,
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(result);
    }
}
