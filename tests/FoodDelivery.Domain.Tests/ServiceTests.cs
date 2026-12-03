using FoodDelivery.Application;
using FoodDelivery.Contracts;
using FoodDelivery.Infrastructure;
using Xunit;

namespace FoodDelivery.Domain.Tests;

/// <summary>Проверки сервисов и репозиториев.</summary>
public class ServiceTests
{
    /// <summary>Проверяет, что создание и изменение заказа отражаются в аналитике.</summary>
    [Fact]
    public void OrderChangesAreReflectedInAnalytics()
    {
        var repository = new FoodDeliveryRepository();
        var orders = new OrderService(repository);
        var analytics = new AnalyticsService(repository);
        var order = new OrderDto(0, 2, 1, DateTimeOffset.Parse("2026-02-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-02-01T00:05:00Z"), 5900m);

        var created = orders.Create(order);
        Assert.Equal(created.Id, Assert.Single(analytics.GetFastestOrders()).Id);
        Assert.Equal(new[] { 1, 2 }, analytics.GetTopClients().Select(client => client.ClientId));

        orders.Delete(created.Id);
        Assert.Equal(new[] { 4, 16 }, analytics.GetFastestOrders().Select(item => item.Id));
    }

    /// <summary>Проверяет защиту связанных сущностей и недопустимых ссылок.</summary>
    [Fact]
    public void ServicesRejectInvalidReferencesAndReferencedDeletion()
    {
        var repository = new FoodDeliveryRepository();
        var clients = new ClientService(repository);
        var dishes = new DishService(repository);

        Assert.Throws<EntityConflictException>(() => clients.Delete(1));
        Assert.Throws<EntityNotFoundException>(() => clients.GetById(999));
        Assert.Throws<ArgumentException>(() => dishes.Create(new DishDto(0, "Блюдо", 100, 100m, 999, 1)));
    }

    /// <summary>Проверяет аналитику при отсутствии заказов.</summary>
    [Fact]
    public void AnalyticsReturnEmptyResultsWhenThereAreNoOrders()
    {
        var repository = new FoodDeliveryRepository();
        var orders = new OrderService(repository);
        var items = new OrderItemService(repository);
        var analytics = new AnalyticsService(repository);

        foreach (var item in items.GetAll()) items.Delete(item.Id);
        foreach (var order in orders.GetAll()) orders.Delete(order.Id);

        Assert.Empty(analytics.GetFastestOrders());
        Assert.Empty(analytics.GetTopClients());
        Assert.Empty(analytics.GetTopRestaurants());
    }

    /// <summary>Проверяет статистику заказа с блюдами разных категорий.</summary>
    [Fact]
    public void CategoryStatisticsCountOrdersOnceInEachCategory()
    {
        var repository = new FoodDeliveryRepository();
        var analytics = new AnalyticsService(repository);
        var start = DateTimeOffset.Parse("2026-02-01T00:00:00Z");
        var end = DateTimeOffset.Parse("2026-05-01T00:00:00Z");

        var statistics = analytics.GetCategoryStatistics(start, end);
        var pizza = Assert.Single(statistics, item => item.CategoryId == 1);
        var desserts = Assert.Single(statistics, item => item.CategoryId == 7);
        Assert.Equal(4, pizza.OrderCount);
        Assert.Equal(7300m, pizza.TotalOrderAmount);
        Assert.Equal(1, desserts.OrderCount);
        Assert.Equal(750m, desserts.TotalOrderAmount);
        Assert.Throws<ArgumentException>(() => analytics.GetCategoryStatistics(end, start));
    }
}
