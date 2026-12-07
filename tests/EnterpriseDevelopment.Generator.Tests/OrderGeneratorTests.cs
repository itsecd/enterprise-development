using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using EnterpriseDevelopment.Generator.Options;
using EnterpriseDevelopment.Generator.Services;

namespace EnterpriseDevelopment.Generator.Tests;

public class OrderGeneratorTests
{
    private static readonly ClientDto[] Clients = [new(42, "Клиент", "", "")];
    private static readonly RestaurantDto[] Restaurants =
    [
        new(73, "Первый ресторан", "", 0, default, default),
        new(74, "Второй ресторан", "", 0, default, default),
        new(75, "Ресторан без блюд", "", 0, default, default)
    ];
    private static readonly DishDto[] Dishes =
    [
        new(103, "Первое блюдо", 200, 300, 1, 73),
        new(104, "Второе блюдо", 200, 350, 1, 73),
        new(105, "Третье блюдо", 200, 400, 1, 74),
        new(106, "Блюдо неизвестного ресторана", 200, 400, 1, 76)
    ];

    [Fact]
    public async Task GenerateBatchesAsync_CreatesOrdersFromCatalog()
    {
        var generator = CreateGenerator();
        var batches = new List<IReadOnlyList<CreateOrderDto>>();
        var cancellationToken = TestContext.Current.CancellationToken;

        await foreach (var batch in generator.GenerateBatchesAsync(
            Clients, Restaurants, [.. Dishes, Dishes[0]], cancellationToken))
        {
            batches.Add(batch);
        }

        Assert.Equal(2, batches.Count);
        Assert.All(batches, batch => Assert.Equal(5, batch.Count));
        Assert.All(batches.SelectMany(batch => batch), order =>
        {
            Assert.Equal(Clients[0].Id, order.ClientId);
            Assert.Contains(order.RestaurantId, new[] { 73, 74 });
            Assert.InRange(order.DishIds.Count, 1, 2);
            Assert.Equal(order.DishIds.Count, order.DishIds.Distinct().Count());
            Assert.All(order.DishIds, dishId => Assert.Contains(Dishes,
                dish => dish.Id == dishId && dish.RestaurantId == order.RestaurantId));
            Assert.Equal(TimeSpan.Zero, order.CreatedAt.Offset);
            Assert.Equal(TimeSpan.Zero, order.DeliveredAt.Offset);
            Assert.InRange((order.DeliveredAt - order.CreatedAt).TotalMinutes, 15, 60);
        });
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public async Task GenerateBatchesAsync_ReturnsNoOrdersWithoutRequiredData(
        bool hasClients, bool hasRestaurants, bool hasMatchingDishes)
    {
        var generator = CreateGenerator();
        var cancellationToken = TestContext.Current.CancellationToken;

        await foreach (var batch in generator.GenerateBatchesAsync(
            hasClients ? Clients : [],
            hasRestaurants ? Restaurants : [],
            hasMatchingDishes ? Dishes : [Dishes[^1]],
            cancellationToken))
        {
            Assert.Fail("При неполном каталоге генератор не должен возвращать пакеты");
        }
    }

    private static OrderGenerator CreateGenerator()
    {
        return new OrderGenerator(Microsoft.Extensions.Options.Options.Create(new OrderGenerationOptions
        {
            BatchCount = 2,
            BatchSize = 5,
            MaxDishesPerOrder = 2,
            MinDeliveryMinutes = 15,
            MaxDeliveryMinutes = 60
        }));
    }
}
