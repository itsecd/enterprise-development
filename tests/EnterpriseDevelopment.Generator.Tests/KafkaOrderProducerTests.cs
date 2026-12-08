using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Generator.Options;
using EnterpriseDevelopment.Generator.Services;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace EnterpriseDevelopment.Generator.Tests;

public class KafkaOrderProducerTests
{
    private const string Topic = "test-generated-orders";
    private static readonly CreateOrderDto Order = new(
        42, 73, [103, 104],
        new DateTimeOffset(2026, 12, 7, 10, 0, 0, TimeSpan.Zero),
        new DateTimeOffset(2026, 12, 7, 10, 30, 0, TimeSpan.Zero));

    private readonly IProducer<Null, string> _producer = Substitute.For<IProducer<Null, string>>();

    [Fact]
    public async Task ProduceAsync_SendsOrderAsJsonAndWaitsForDelivery()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var delivery = new TaskCompletionSource<DeliveryResult<Null, string>>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        _producer.ProduceAsync(Topic, Arg.Any<Message<Null, string>>(), cancellationToken)
            .Returns(delivery.Task);

        var sending = CreateProducer().ProduceAsync(Order, cancellationToken);
        Assert.False(sending.IsCompleted);

        delivery.SetResult(new DeliveryResult<Null, string> { Topic = Topic });
        await sending;

        _ = _producer.Received(1).ProduceAsync(
            Topic,
            Arg.Is<Message<Null, string>>(message => message.Value == JsonSerializer.Serialize(Order)),
            cancellationToken);
    }

    [Theory]
    [InlineData(ErrorCode.TopicAuthorizationFailed)]
    [InlineData(ErrorCode.Local_MsgTimedOut)]
    public async Task ProduceAsync_PropagatesDeliveryErrorWithoutSendingAgain(ErrorCode errorCode)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var failure = new ProduceException<Null, string>(
            new Error(errorCode), new DeliveryResult<Null, string> { Topic = Topic });
        _producer.ProduceAsync(Topic, Arg.Any<Message<Null, string>>(), cancellationToken)
            .Returns(Task.FromException<DeliveryResult<Null, string>>(failure));

        var exception = await Assert.ThrowsAsync<ProduceException<Null, string>>(
            () => CreateProducer().ProduceAsync(Order, cancellationToken));

        Assert.Same(failure, exception);
        _ = _producer.Received(1).ProduceAsync(
            Topic, Arg.Any<Message<Null, string>>(), cancellationToken);
    }

    [Fact]
    public async Task ProduceAsync_WithCanceledToken_DoesNotSendOrder()
    {
        var cancellationToken = new CancellationToken(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CreateProducer().ProduceAsync(Order, cancellationToken));

        Assert.Empty(_producer.ReceivedCalls());
    }

    private KafkaOrderProducer CreateProducer()
    {
        return new KafkaOrderProducer(
            _producer,
            Microsoft.Extensions.Options.Options.Create(new KafkaOptions { Topic = Topic }),
            NullLogger<KafkaOrderProducer>.Instance);
    }
}
