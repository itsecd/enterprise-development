using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Generator.Options;
using EnterpriseDevelopment.Generator.Services;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OptionsFactory = Microsoft.Extensions.Options.Options;

namespace EnterpriseDevelopment.Generator.Tests;

public class OrderGenerationWorkerTests
{
    private const string CatalogTopic = "generation-catalog";
    private const string OrdersTopic = "generated-orders";
    private static readonly GenerationCatalogDto Catalog = new(
        [new(42, "Клиент", "", "")],
        [new(73, "Ресторан", "", 0, default, default)],
        [new(103, "Блюдо", 200, 300, 1, 73)]);

    private readonly IConsumer<Ignore, string> _consumer = Substitute.For<IConsumer<Ignore, string>>();
    private readonly IProducer<Null, string> _producer = Substitute.For<IProducer<Null, string>>();
    private readonly CancellationToken _testToken = TestContext.Current.CancellationToken;

    [Fact]
    public async Task ExecuteAsync_SkipsInvalidCatalogsAndPublishesConfiguredOrders()
    {
        _consumer.Consume(Arg.Any<CancellationToken>()).Returns(
            _ => throw new ConsumeException(new ConsumeResult<byte[], byte[]>(),
                new Error(ErrorCode.UnknownTopicOrPart)),
            _ => Result("{"),
            _ => Result("{\"Clients\":null,\"Restaurants\":[],\"Dishes\":[]}"),
            _ => Result(JsonSerializer.Serialize(Catalog with { Clients = [] })),
            _ => Result(JsonSerializer.Serialize(Catalog)));
        var catalogRead = false;
        _consumer.When(consumer => consumer.Close()).Do(_ => catalogRead = true);
        var sent = new List<CreateOrderDto>();
        _producer.ProduceAsync(OrdersTopic, Arg.Any<Message<Null, string>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                Assert.True(catalogRead);
                var json = call.Arg<Message<Null, string>>().Value;
                sent.Add(JsonSerializer.Deserialize<CreateOrderDto>(json)!);
                return new DeliveryResult<Null, string> { Topic = OrdersTopic };
            });

        using var worker = CreateWorker();
        await worker.StartAsync(_testToken);
        await worker.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5), _testToken);

        Assert.Equal(15, sent.Count);
        Assert.All(sent, order =>
        {
            Assert.Equal(42, order.ClientId);
            Assert.Equal(73, order.RestaurantId);
            Assert.Equal(103, Assert.Single(order.DishIds));
        });
        _consumer.Received(1).Subscribe(CatalogTopic);
        _consumer.Received(1).Close();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExecuteAsync_StopsWithoutOrdersOnCancellationOrCatalogTimeout(bool cancel)
    {
        var reading = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _consumer.Consume(Arg.Any<CancellationToken>()).Returns(call =>
        {
            var token = call.Arg<CancellationToken>();
            reading.SetResult();
            token.WaitHandle.WaitOne();
            throw new OperationCanceledException(token);
        });

        using var worker = CreateWorker();
        await worker.StartAsync(_testToken);
        await reading.Task.WaitAsync(TimeSpan.FromSeconds(5), _testToken);
        if (cancel)
        {
            await worker.StopAsync(_testToken);
        }

        await worker.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5), _testToken);
        Assert.Empty(_producer.ReceivedCalls());
        _consumer.Received(1).Close();
    }

    [Fact]
    public async Task ExecuteAsync_StopsSendingAfterKafkaFailure()
    {
        _consumer.Consume(Arg.Any<CancellationToken>()).Returns(Result(JsonSerializer.Serialize(Catalog)));
        var failure = new KafkaException(new Error(ErrorCode.TopicAuthorizationFailed));
        _producer.ProduceAsync(OrdersTopic, Arg.Any<Message<Null, string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DeliveryResult<Null, string>>(failure));

        using var worker = CreateWorker();
        await worker.StartAsync(_testToken);
        var exception = await Assert.ThrowsAsync<KafkaException>(
            () => worker.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5), _testToken));

        Assert.Same(failure, exception);
        _ = _producer.Received(1).ProduceAsync(OrdersTopic,
            Arg.Any<Message<Null, string>>(), Arg.Any<CancellationToken>());
    }

    private static ConsumeResult<Ignore, string> Result(string json)
    {
        return new ConsumeResult<Ignore, string>
        {
            Topic = CatalogTopic,
            Message = new Message<Ignore, string> { Value = json }
        };
    }

    private OrderGenerationWorker CreateWorker()
    {
        var reader = new KafkaCatalogReader(_consumer,
            OptionsFactory.Create(new CatalogSubscriptionOptions
            {
                Topic = CatalogTopic,
                WaitTimeoutSeconds = 1,
                RetryDelayMilliseconds = 1
            }),
            NullLogger<KafkaCatalogReader>.Instance);
        var generator = new OrderGenerator(OptionsFactory.Create(new OrderGenerationOptions
        {
            BatchCount = 3,
            BatchSize = 5,
            MaxDishesPerOrder = 3,
            MinDeliveryMinutes = 15,
            MaxDeliveryMinutes = 60
        }));
        var producer = new KafkaOrderProducer(_producer, OptionsFactory.Create(new KafkaOptions { Topic = OrdersTopic }),
            NullLogger<KafkaOrderProducer>.Instance);
        return new OrderGenerationWorker(reader, generator, producer, NullLogger<OrderGenerationWorker>.Instance);
    }
}
