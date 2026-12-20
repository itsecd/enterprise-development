using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaBookingPublisher(
    IProducer<string, string> producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaBookingPublisher> logger)
{
    private readonly ResiliencePipeline _retry = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<KafkaException>(e => KafkaErrorClassifier.IsTransient(e.Error)),
            MaxRetryAttempts = int.MaxValue,
            Delay = TimeSpan.FromSeconds(options.Value.RetryDelaySeconds),
            OnRetry = args =>
            {
                logger.LogWarning(args.Outcome.Exception,
                    "Повторная отправка бронирования, попытка {Attempt}", args.AttemptNumber + 1);
                return ValueTask.CompletedTask;
            }
        }).Build();

    public async Task PublishAsync(BookingEditDto booking, CancellationToken cancellationToken)
    {
        var message = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString("N"),
            Value = JsonSerializer.Serialize(booking, JsonSerializerOptions.Web)
        };
        await _retry.ExecuteAsync(async token =>
        {
            await producer.ProduceAsync(options.Value.BookingTopic, message, token);
        }, cancellationToken);
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Отправлена заявка {OperationId} клиента {ClientId}", message.Key, booking.ClientId);
    }
}
