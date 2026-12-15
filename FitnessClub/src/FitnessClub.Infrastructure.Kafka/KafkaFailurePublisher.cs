using System.Globalization;
using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class KafkaFailurePublisher(
    KafkaConnectionOptions connection,
    KafkaProducerOptions options,
    ILogger<KafkaFailurePublisher> logger)
    : IDisposable
{
    internal const string RetryCountHeader = "retry-count";

    private readonly IProducer<string, string> _producer = new ProducerBuilder<string, string>(
        KafkaClientConfigFactory.CreateProducer(connection, options)).Build();

    public async Task SendToRetryAsync(
        string topic, ConsumeResult<string, string> result, int retryCount,
        CancellationToken cancellationToken)
    {
        var headers = new Headers();

        if (result.Message.Headers is not null)
        {
            foreach (var header in result.Message.Headers)
            {
                headers.Add(header.Key, header.GetValueBytes());
            }
        }

        headers.Remove(RetryCountHeader);
        headers.Add(RetryCountHeader, Encoding.UTF8.GetBytes(
            retryCount.ToString(CultureInfo.InvariantCulture)));

        var message = new Message<string, string>
        {
            Key = result.Message.Key, 
            Value = result.Message.Value, 
            Headers = headers
        };

        await _producer.ProduceAsync(topic, message, cancellationToken);

        logger.LogWarning(
            "Сообщение {Key} отправлено в {Topic}. " +
            "Номер повторной попытки: {RetryCount}", message.Key, topic, retryCount);
    }

    public async Task SendToDeadLetterAsync(
        string topic, ConsumeResult<string, string> result, int retryCount,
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

        await _producer.ProduceAsync(topic, message, cancellationToken);
        logger.LogError(exception, "Сообщение {Key} отправлено в DLT {Topic}",
            message.Key, topic);
    }

    public void Dispose() => _producer.Dispose();
}