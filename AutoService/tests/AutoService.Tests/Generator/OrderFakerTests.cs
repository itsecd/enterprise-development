using System.ComponentModel.DataAnnotations;
using AutoService.Application.Mapping;
using AutoService.Application.Services;
using AutoService.Contracts.Enums;
using AutoService.Domain.Seeds;
using AutoService.Generator.Generation;
using AutoService.Generator.ReferenceData;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;

namespace AutoService.Tests.Generator;

/// <summary>
/// Тесты генератора заказов на начальных данных
/// </summary>
public class OrderFakerTests
{
    private readonly AutoServiceData _data = new();

    private readonly OrderFaker _faker = new();

    /// <summary>
    /// Проверяет, что заказы ссылаются на существующие записи, работы подходят механику,
    /// а даты и остальные поля проходят проверку DTO
    /// </summary>
    [Fact]
    public void GeneratedOrdersFollowServiceRules()
    {
        var snapshot = CreateSnapshot();
        var now = DateTimeOffset.UtcNow;

        var orders = _faker.Generate(snapshot, 200, now);

        Assert.Equal(200, orders.Count);
        Assert.All(orders, order =>
        {
            Assert.Contains(snapshot.Cars, car => car.Id == order.CarId);
            var mechanic = Assert.Single(snapshot.Mechanics, item => item.Id == order.MechanicId);

            Assert.InRange(order.WorkTypeIds.Count, 1, 3);
            Assert.Equal(order.WorkTypeIds.Count, order.WorkTypeIds.Distinct().Count());
            Assert.All(order.WorkTypeIds, id =>
            {
                var workType = snapshot.WorkTypes.Single(item => item.Id == id);
                Assert.Equal(mechanic.Specialization, workType.Category);
            });

            Assert.InRange(order.ReceivedAt, now.AddDays(-30), now);
            Assert.True(order.IssuedAt is null || (order.IssuedAt >= order.ReceivedAt && order.IssuedAt <= now));
            Assert.True(Validator.TryValidateObject(order, new ValidationContext(order), null, true));
        });
    }

    /// <summary>
    /// Проверяет, что сервис заказов принимает все сгенерированные заказы
    /// </summary>
    [Fact]
    public async Task GeneratedOrdersAreAcceptedByOrderService()
    {
        var store = new InMemoryStore(_data);
        var service = new OrderService(
            new OrderRepository(store),
            new CarRepository(store),
            new MechanicRepository(store),
            new WorkTypeRepository(store));

        var orders = _faker.Generate(CreateSnapshot(), 50, DateTimeOffset.UtcNow);
        foreach (var order in orders)
        {
            await service.CreateAsync(order, TestContext.Current.CancellationToken);
        }

        Assert.Equal(70, store.Orders.Count);
    }

    /// <summary>
    /// Проверяет, что без механиков, которым подходят имеющиеся работы, заказы не создаются
    /// </summary>
    [Fact]
    public void GenerateReturnsEmptyListWhenNoMechanicFitsWorkTypes()
    {
        var full = CreateSnapshot();
        var snapshot = new ReferenceDataSnapshot(
            full.Cars,
            [.. full.Mechanics.Where(mechanic => mechanic.Specialization == SpecializationDto.Diagnostics)],
            [.. full.WorkTypes.Where(workType => workType.Category == SpecializationDto.EngineRepair)]);

        var orders = _faker.Generate(snapshot, 10, DateTimeOffset.UtcNow);

        Assert.Empty(orders);
    }

    /// <summary>
    /// Собирает данные для генератора так же, как их отдаёт API
    /// </summary>
    private ReferenceDataSnapshot CreateSnapshot()
    {
        return new ReferenceDataSnapshot(
            [.. _data.Cars.Select(car => car.ToDto())],
            [.. _data.Mechanics.Select(mechanic => mechanic.ToDto())],
            [.. _data.WorkTypes.Select(workType => workType.ToDto())]);
    }
}
