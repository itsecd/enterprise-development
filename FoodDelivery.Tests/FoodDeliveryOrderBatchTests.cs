using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Generator.Services;

namespace FoodDelivery.Tests;

/// <summary>
/// Модульные тесты генератора контрактов заказов на Bogus и пакетного сохранения заказов
/// </summary>
public class FoodDeliveryOrderBatchTests
{
    /// <summary>
    /// Проверка генерации партии контрактов заказов через Bogus
    /// </summary>
    [Fact]
    public void GenerateBatch_ReturnsValidOrderContractsWithItems()
    {
        const int expectedBatchSize = 10;
        var generator = new OrderContractGenerator();

        var batch = generator.GenerateBatch(expectedBatchSize);

        Assert.Equal(expectedBatchSize, batch.Count);
        Assert.All(batch, contract =>
        {
            Assert.InRange(contract.CustomerId, 1, 10);
            Assert.InRange(contract.RestaurantId, 1, 4);
            Assert.False(string.IsNullOrWhiteSpace(contract.DeliveryAddress));
            Assert.NotNull(contract.CreatedAt);
            Assert.True(contract.DeliveryFee > 0);
            Assert.NotEmpty(contract.Items);
            Assert.All(contract.Items, item =>
            {
                Assert.InRange(item.DishId, 1, 10);
                Assert.True(item.Quantity > 0);
                Assert.True(item.UnitPrice > 0);
            });
        });
    }

    /// <summary>
    /// Проверка пакетного сохранения заказов с расчётом итоговой стоимости и позиций
    /// </summary>
    [Fact]
    public async Task CreateBatch_ValidOrders_PersistsOrdersWithCalculatedTotals()
    {
        const int expectedBatchCount = 2;
        const decimal expectedFirstOrderTotal = 1500m;
        const decimal expectedSecondOrderTotal = 1230m;
        var fixture = new FoodDeliveryFixture();
        var initialCount = (await fixture.OrderService.GetAll()).Count;

        List<OrderCreateUpdateDto> batch =
        [
            new()
            {
                CustomerId = 1,
                RestaurantId = 1,
                CourierId = 2,
                CreatedAt = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2024, 6, 1, 12, 35, 0, DateTimeKind.Utc),
                DeliveryAddress = "ул. Гагарина, д. 15",
                Status = OrderStatus.Delivered,
                PaymentMethod = PaymentMethod.Card,
                DeliveryFee = 150m,
                Items =
                [
                    new() { DishId = 1, Quantity = 3, UnitPrice = 450m }
                ]
            },
            new()
            {
                CustomerId = 2,
                RestaurantId = 2,
                CourierId = 3,
                CreatedAt = new DateTime(2024, 6, 2, 18, 0, 0, DateTimeKind.Utc),
                DeliveryAddress = "ул. Садовая, д. 42",
                Status = OrderStatus.Preparing,
                PaymentMethod = PaymentMethod.Online,
                DeliveryFee = 200m,
                Items =
                [
                    new() { DishId = 4, Quantity = 1, UnitPrice = 890m },
                    new() { DishId = 6, Quantity = 1, UnitPrice = 140m }
                ]
            }
        ];

        var created = await fixture.OrderService.CreateBatch(batch);
        var allOrders = await fixture.OrderService.GetAll();
        var firstOrderItems = await fixture.OrderService.GetOrderItems(created[0].Id);

        Assert.Equal(expectedBatchCount, created.Count);
        Assert.Equal(initialCount + expectedBatchCount, allOrders.Count);
        Assert.Equal(expectedFirstOrderTotal, created[0].Total);
        Assert.Equal(expectedSecondOrderTotal, created[1].Total);
        Assert.Single(firstOrderItems);
    }

    /// <summary>
    /// Проверка атомарного отклонения всей партии при некорректной ссылке во втором заказе
    /// </summary>
    [Fact]
    public async Task CreateBatch_InvalidReferenceInBatch_DoesNotPersistPartialOrders()
    {
        const int invalidCustomerId = 999;
        var fixture = new FoodDeliveryFixture();
        var initialCount = (await fixture.OrderService.GetAll()).Count;

        List<OrderCreateUpdateDto> batch =
        [
            new()
            {
                CustomerId = 1,
                RestaurantId = 1,
                DeliveryAddress = "ул. Мира, д. 10",
                Status = OrderStatus.Created,
                PaymentMethod = PaymentMethod.Card,
                DeliveryFee = 100m,
                Items = [new() { DishId = 1, Quantity = 1, UnitPrice = 450m }]
            },
            new()
            {
                CustomerId = invalidCustomerId,
                RestaurantId = 1,
                DeliveryAddress = "ул. Мира, д. 12",
                Status = OrderStatus.Created,
                PaymentMethod = PaymentMethod.Cash,
                DeliveryFee = 100m,
                Items = [new() { DishId = 1, Quantity = 1, UnitPrice = 450m }]
            }
        ];

        await Assert.ThrowsAsync<KeyNotFoundException>(() => fixture.OrderService.CreateBatch(batch));

        var afterCount = (await fixture.OrderService.GetAll()).Count;
        Assert.Equal(initialCount, afterCount);
    }
}
