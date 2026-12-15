using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Exceptions;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class KafkaEntityEventPublisher<TDto>(
    KafkaConnectionOptions connection,
    KafkaProducerOptions options,
    string topic,
    ILogger<KafkaEntityEventPublisher<TDto>> logger)
    : IEntityEventPublisher<TDto>, IDisposable
{
    private readonly IProducer<string, string> _producer =
        new ProducerBuilder<string, string>(
            KafkaClientConfigFactory.CreateProducer(options))
        .Build();

    public async Task PublishAsync(
        EntityChangedEvent<TDto> entityChangedEvent,
        CancellationToken cancellationToken = default)
    {
        var message = new Message<string, string>
        {
            Key = entityChangedEvent.EntityId.ToString(),
            Value = JsonSerializer.Serialize(entityChangedEvent),
            Headers =
            [
                new Header(
                    "event-type",
                    Encoding.UTF8.GetBytes(entityChangedEvent.EventType))
            ]
        };

        try
        {
            var result = await _producer.ProduceAsync(options.Topic, message, cancellationToken);
            if(logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug(
                    "Событие {EventType} с ключом {Key} опубликовано " +
                    "в топик {Topic}, партиция {Partition}, offset {Offset}",
                    entityChangedEvent.EventType,
                    message.Key,
                    result.Topic,
                    result.Partition.Value,
                    result.Offset.Value);
            }
        }
        catch (KafkaException exception)
        {
            var isTransient = !exception.Error.IsFatal &&
                exception.Error.Code is 
                    ErrorCode.Local_MsgTimedOut or
                    ErrorCode.Local_QueueFull or
                    ErrorCode.Local_Transport or
                    ErrorCode.Local_AllBrokersDown ;
            throw new EventPublicationException(
                "Не удалось опубликовать событие" + 
                $"{entityChangedEvent.EventType} в топик {options.Topic}",
                isTransient,
                exception);
        }
    }

    public void Dispose() => _producer.Dispose();
}
