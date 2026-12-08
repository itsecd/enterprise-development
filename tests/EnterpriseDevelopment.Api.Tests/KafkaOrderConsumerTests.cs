using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Api.BackgroundServices;
using EnterpriseDevelopment.Api.Options;
using EnterpriseDevelopment.Application.Exceptions;
using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using NSubstitute;

namespace EnterpriseDevelopment.Api.Tests;

public class KafkaOrderConsumerTests
{
    private const string Topic = "generated-orders";
    private static readonly CreateOrderDto Order = new(
        42, 73, [103, 104],
        new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.FromHours(4)),
        new DateTimeOffset(2026, 12, 8, 10, 30, 0, TimeSpan.FromHours(4)));

    private readonly IConsumer<Ignore, string> _consumer = Substitute.For<IConsumer<Ignore, string>>();
    private readonly IOrderService _orderService = Substitute.For<IOrderService>();
    private readonly CancellationToken _testToken = TestContext.Current.CancellationToken;

    [Fact]
    public async Task ExecuteAsync_DeserializesAndSavesOrderBeforeCommit()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_testToken);
        var saving = new TaskCompletionSource<OrderDto>(TaskCreationOptions.RunContinuationsAsynchronously);
        var receivedOrder = new TaskCompletionSource<CreateOrderDto>(TaskCreationOptions.RunContinuationsAsynchronously);
        var result = SetMessage(JsonSerializer.Serialize(Order), cancellation);
        _orderService.CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            receivedOrder.SetResult(call.Arg<CreateOrderDto>());
            return saving.Task;
        });

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(cancellation.Token);

        try
        {
            var actual = await receivedOrder.Task.WaitAsync(_testToken);
            Assert.Equal(Order.ClientId, actual.ClientId);
            Assert.Equal(Order.RestaurantId, actual.RestaurantId);
            Assert.Equal(Order.DishIds, actual.DishIds);
            Assert.Equal(Order.CreatedAt, actual.CreatedAt);
            Assert.Equal(Order.DeliveredAt, actual.DeliveredAt);
            Assert.Equal(TimeSpan.Zero, actual.CreatedAt.Offset);
            Assert.Equal(TimeSpan.Zero, actual.DeliveredAt.Offset);
            _consumer.DidNotReceive().Commit(result);
        }
        finally
        {
            saving.SetResult(new OrderDto(1, Order.ClientId, Order.RestaurantId,
                Order.DishIds, Order.CreatedAt, Order.DeliveredAt, 0, null));
            await worker.ExecuteTask!.WaitAsync(_testToken);
        }

        _consumer.Received(1).Subscribe(Topic);
        _consumer.Received(1).Commit(result);
        _consumer.Received(1).Close();
    }

    [Fact]
    public async Task ExecuteAsync_TemporaryDatabaseFailureDoesNotCommitOrConsumeNextOrder()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_testToken);
        SetMessage(JsonSerializer.Serialize(Order), cancellation);
        var failure = new DbUpdateException("Ошибка записи",
            new NpgsqlException("Недоступен PostgreSQL", new TimeoutException()));
        _orderService.CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<OrderDto>(failure));

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(cancellation.Token);

        var actual = await Assert.ThrowsAsync<DbUpdateException>(
            () => worker.ExecuteTask!.WaitAsync(_testToken));

        Assert.Same(failure, actual);
        _ = _orderService.Received(3).CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>());
        _consumer.Received(1).Consume(Arg.Any<CancellationToken>());
        _consumer.DidNotReceive().Commit(Arg.Any<ConsumeResult<Ignore, string>>());
        _consumer.Received(1).Close();
    }

    [Fact]
    public async Task ExecuteAsync_RetriesKafkaCommitWithoutSavingOrderAgain()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_testToken);
        var result = SetMessage(JsonSerializer.Serialize(Order), cancellation);
        var savedOrder = new OrderDto(1, Order.ClientId, Order.RestaurantId,
            Order.DishIds, Order.CreatedAt, Order.DeliveredAt, 0, null);
        _orderService.CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>())
            .Returns(savedOrder);
        _consumer.When(consumer => consumer.Commit(result)).Do(
            Callback.First(_ => throw new KafkaException(new Error(ErrorCode.Local_TimedOut)))
                .Then(_ => { }));

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(cancellation.Token);
        await worker.ExecuteTask!.WaitAsync(_testToken);

        _ = _orderService.Received(1).CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>());
        _consumer.Received(2).Commit(result);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("null")]
    public async Task ExecuteAsync_SkipsMalformedMessages(string json)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_testToken);
        var result = SetMessage(json, cancellation);

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(cancellation.Token);
        await worker.ExecuteTask!.WaitAsync(_testToken);

        _ = _orderService.DidNotReceive().CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>());
        _consumer.Received(1).Commit(result);
    }

    [Fact]
    public async Task ExecuteAsync_SkipsInvalidOrderAndCommitsItsOffset()
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_testToken);
        var result = SetMessage(JsonSerializer.Serialize(Order), cancellation);
        _orderService.CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<OrderDto>(new OrderDishRestaurantMismatchException("Блюдо другого ресторана")));

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(cancellation.Token);
        await worker.ExecuteTask!.WaitAsync(_testToken);

        _ = _orderService.Received(1).CreateAsync(Arg.Any<CreateOrderDto>(), Arg.Any<CancellationToken>());
        _consumer.Received(1).Commit(result);
    }

    [Fact]
    public async Task StopAsync_CancelsReadAndClosesConsumer()
    {
        var reading = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _consumer.Consume(Arg.Any<CancellationToken>()).Returns(call =>
        {
            var token = call.Arg<CancellationToken>();
            reading.SetResult();
            token.WaitHandle.WaitOne();
            token.ThrowIfCancellationRequested();
            throw new InvalidOperationException();
        });

        await using var services = CreateServices();
        using var worker = CreateWorker(services);
        await worker.StartAsync(_testToken);
        await reading.Task.WaitAsync(_testToken);
        await worker.StopAsync(_testToken);

        Assert.True(worker.ExecuteTask!.IsCompletedSuccessfully);
        _consumer.Received(1).Close();
        _consumer.DidNotReceive().Commit(Arg.Any<ConsumeResult<Ignore, string>>());
    }

    private ConsumeResult<Ignore, string> SetMessage(string json, CancellationTokenSource cancellation)
    {
        var result = new ConsumeResult<Ignore, string>
        {
            Topic = Topic,
            Partition = new Partition(0),
            Offset = new Offset(1),
            Message = new Message<Ignore, string> { Value = json }
        };
        _consumer.Consume(Arg.Any<CancellationToken>()).Returns(_ => result, call =>
        {
            cancellation.Cancel();
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            throw new InvalidOperationException();
        });
        return result;
    }

    private ServiceProvider CreateServices()
    {
        return new ServiceCollection()
            .AddScoped<IOrderService>(_ => _orderService)
            .BuildServiceProvider(validateScopes: true);
    }

    private KafkaOrderConsumer CreateWorker(IServiceProvider services)
    {
        return new KafkaOrderConsumer(_consumer, services.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Options.Options.Create(new KafkaConsumerOptions
            {
                Topic = Topic,
                MaxRetries = 2,
                RetryDelayMilliseconds = 1
            }),
            NullLogger<KafkaOrderConsumer>.Instance);
    }
}
