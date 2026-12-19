using System.Text;
using System.Text.Json;
using AutoService.Application.Services;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Messaging;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;
using AutoService.Infrastructure.Nats;
using Microsoft.Extensions.Logging.Abstractions;

namespace AutoService.Tests.Messaging;

/// <summary>
/// Тесты обработки сообщений с заказами из NATS
/// </summary>
public class OrderMessageHandlerTests
{
    private readonly InMemoryStore _store = new(new AutoServiceData());

    private readonly OrderMessageHandler _handler;

    /// <summary>
    /// Создаёт обработчик поверх сервиса заказов и хранилищ в памяти
    /// </summary>
    public OrderMessageHandlerTests()
    {
        var service = new OrderService(
            new OrderRepository(_store),
            new CarRepository(_store),
            new MechanicRepository(_store),
            new WorkTypeRepository(_store));
        _handler = new OrderMessageHandler(service, NullLogger<OrderMessageHandler>.Instance);
    }

    /// <summary>
    /// Проверяет, что корректный заказ сохраняется
    /// </summary>
    [Fact]
    public async Task ValidOrderIsSaved()
    {
        var payload = Serialize(CreateOrder(mechanicId: 1, workTypeIds: [1, 2]));

        var result = await _handler.HandleAsync(payload, TestContext.Current.CancellationToken);

        Assert.Equal(OrderMessageResult.Saved, result);
        Assert.Equal(21, _store.Orders.Count);
    }

    /// <summary>
    /// Проверяет, что сообщение не в формате заказа отклоняется
    /// </summary>
    [Fact]
    public async Task BrokenMessageIsRejected()
    {
        var result = await _handler.HandleAsync(Encoding.UTF8.GetBytes("не заказ"),
            TestContext.Current.CancellationToken);

        Assert.Equal(OrderMessageResult.Rejected, result);
        Assert.Equal(20, _store.Orders.Count);
    }

    /// <summary>
    /// Проверяет, что заказ с выдачей раньше приёма отклоняется проверкой DTO
    /// </summary>
    [Fact]
    public async Task OrderWithIssueBeforeReceiveIsRejected()
    {
        var order = CreateOrder(mechanicId: 1, workTypeIds: [1]);
        order.IssuedAt = order.ReceivedAt.AddHours(-1);

        var result = await _handler.HandleAsync(Serialize(order), TestContext.Current.CancellationToken);

        Assert.Equal(OrderMessageResult.Rejected, result);
        Assert.Equal(20, _store.Orders.Count);
    }

    /// <summary>
    /// Проверяет, что заказ с работой другой специализации отклоняется правилами сервиса
    /// </summary>
    [Fact]
    public async Task OrderWithWorkOfOtherSpecializationIsRejected()
    {
        var payload = Serialize(CreateOrder(mechanicId: 1, workTypeIds: [5]));

        var result = await _handler.HandleAsync(payload, TestContext.Current.CancellationToken);

        Assert.Equal(OrderMessageResult.Rejected, result);
        Assert.Equal(20, _store.Orders.Count);
    }

    private static OrderEditDto CreateOrder(int mechanicId, List<int> workTypeIds)
    {
        return new OrderEditDto
        {
            CarId = 1,
            MechanicId = mechanicId,
            WorkTypeIds = workTypeIds,
            ReceivedAt = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero)
        };
    }

    private static byte[] Serialize(OrderEditDto order)
    {
        return JsonSerializer.SerializeToUtf8Bytes(order, OrderMessaging.SerializerOptions);
    }
}
