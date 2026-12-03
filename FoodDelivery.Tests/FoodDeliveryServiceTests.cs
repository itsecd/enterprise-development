using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Tests;

/// <summary>
/// Модульные тесты прикладных сервисов и аналитических запросов с использованием фикстуры
/// </summary>
public class FoodDeliveryServiceTests(FoodDeliveryFixture fixture) : IClassFixture<FoodDeliveryFixture>
{
    /// <summary>
    /// Проверка получения топ 5 ресторанов по количеству заказов через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetTop5RestaurantsByOrderCount_ReturnsExpectedRestaurants()
    {
        var expectedRestaurantNames = new[]
        {
            "Пиццерия Pizza Tower",
            "Суши-бар DANGANRONPA",
            "Бургерная Machine Party",
            "Кафе YAPYAP",
            "Кофейня Leblanc"
        };

        var topRestaurants = await fixture.AnalyticsService.GetTopRestaurantsByOrderCount(5);

        Assert.Equal(expectedRestaurantNames, topRestaurants.Select(r => r.RestaurantName));
    }

    /// <summary>
    /// Проверка получения заказов с минимальным временем доставки через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetOrdersWithMinDeliveryTime_ReturnsExpectedOrder()
    {
        const int expectedOrderId = 2;
        var expectedMinDuration = TimeSpan.FromMinutes(20);

        var result = await fixture.AnalyticsService.GetOrdersWithMinDeliveryTime();

        Assert.Single(result);
        Assert.Equal(expectedOrderId, result.First().OrderId);
        Assert.Equal(expectedMinDuration, result.First().DeliveryDuration);
    }

    /// <summary>
    /// Проверка получения клиентов выбранного ресторана, упорядоченных по ФИО, через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetCustomersByRestaurantOrderedByFullName_ReturnsExpectedCustomers()
    {
        const int restaurantId = 1;
        var expectedCustomerNames = new[] { "Иванов А.", "Иванов Б." };

        var customers = await fixture.AnalyticsService.GetCustomersByRestaurantOrderedByFullName(restaurantId);

        Assert.Equal(expectedCustomerNames, customers.Select(c => c.FullName));
    }

    /// <summary>
    /// Проверка получения сводной информации о заказах по категориям блюд за период через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetOrderSummaryByCategoryForPeriod_ReturnsExpectedPizzaStats()
    {
        var periodStart = new DateTime(2024, 5, 1, 0, 0, 0);
        var periodEnd = new DateTime(2024, 5, 31, 23, 59, 59);
        const string targetCategory = "Пицца";
        const int expectedOrderCount = 5;
        const decimal expectedTotalAmount = 4420;
        const decimal expectedAverageAmount = 884;

        var summaries = await fixture.AnalyticsService.GetOrderSummaryByCategoryForPeriod(periodStart, periodEnd);
        var pizza = summaries.First(s => s.CategoryName == targetCategory);

        Assert.Equal(expectedOrderCount, pizza.OrderCount);
        Assert.Equal(expectedTotalAmount, pizza.TotalAmount);
        Assert.Equal(expectedAverageAmount, pizza.AverageAmount);
    }

    /// <summary>
    /// Проверка получения клиента с максимальной суммой заказов через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetCustomerWithMaxSpendOnDelivery_ReturnsExpectedCustomer()
    {
        const int expectedCustomerId = 3;
        const string expectedCustomerName = "Иванов В.";
        const decimal expectedTotalSpent = 5930;

        var topCustomer = await fixture.AnalyticsService.GetCustomerWithMaxSpendOnDelivery();

        Assert.NotNull(topCustomer);
        Assert.Equal(expectedCustomerId, topCustomer.CustomerId);
        Assert.Equal(expectedCustomerName, topCustomer.FullName);
        Assert.Equal(expectedTotalSpent, topCustomer.TotalSpent);
    }

    /// <summary>
    /// Проверка получения количества заказов по типам транспорта через AnalyticsService
    /// </summary>
    [Fact]
    public async Task GetOrderCountByTransportType_ReturnsExpectedCounts()
    {
        var expectedTransportStats = new Dictionary<TransportType, int>
        {
            [TransportType.Bicycle] = 4,
            [TransportType.Car] = 4,
            [TransportType.Foot] = 2,
            [TransportType.Scooter] = 2
        };

        var result = await fixture.AnalyticsService.GetOrderCountByTransportType();
        var actualDict = result.ToDictionary(x => x.Transport, x => x.OrderCount);

        Assert.Equal(expectedTransportStats, actualDict);
    }
}
