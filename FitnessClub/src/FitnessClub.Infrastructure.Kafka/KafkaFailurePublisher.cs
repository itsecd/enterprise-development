using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaFailurePublisher(
    IProducer<string, string> producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaFailurePublisher> logger)
{
    public async Task SendToDeadLetterAsync(
        ConsumeResult<string, string> result, int retryCount,
        Exception exception, CancellationToken cancellationToken)
    {
        var deadLetter = new DeadLetterMessage(
            SourceTopic: result.Topic,
            Partition: result.Partition.Value,
            Offset: result.Offset.Value,
            Key: result.Message.Key,
            Payload: result.Message.Value,
            RetryCount: retryCount,
            ErrorType: exception.GetType().Name,
            ErrorMessage: exception.Message,
            FailedAt: DateTime.UtcNow);
        var message = new Message<string, string>
        {
            Key = result.Message.Key,
            Value = JsonSerializer.Serialize(deadLetter)
        };
        await producer.ProduceAsync(options.Value.DeadLetterTopic, message, cancellationToken);
        logger.LogError(exception, "Сообщение {Key} отправлено в DLT {Topic}",
            message.Key, options.Value.DeadLetterTopic);
    }
}
