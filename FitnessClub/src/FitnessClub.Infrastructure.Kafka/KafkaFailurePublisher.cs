using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaFailurePublisher(
    KafkaMessageProducer producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaFailurePublisher> logger)
{
    public async Task SendToDeadLetterAsync(
        ConsumeResult<string, string> result,
        Exception exception, CancellationToken cancellationToken)
    {
        var deadLetter = new DeadLetterMessage(
            SourceTopic: result.Topic,
            Partition: result.Partition.Value,
            Offset: result.Offset.Value,
            Key: result.Message.Key,
            Payload: result.Message.Value,
            ErrorType: exception.GetType().Name,
            ErrorMessage: exception.Message,
            FailedAt: DateTime.UtcNow);
        var message = new Message<string, string>
        {
            Key = result.Message.Key,
            Value = JsonSerializer.Serialize(deadLetter)
        };
        await producer.SendAsync(options.Value.DeadLetterTopic, message, cancellationToken);
        logger.LogError(exception, "Сообщение {Key} отправлено в DLT {Topic}",
            message.Key, options.Value.DeadLetterTopic);
    }
}
