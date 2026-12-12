using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class KafkaEntityEventPublisher<TDto>(
    KafkaOptions options,
    ILogger<KafkaEntityEventPublisher<TDto>> logger) : IEntityEventPublisher<TDto>, IDisposable
{
    private readonly IProducer<string, string> _producer = new ProducerBuilder<string, string>(
        new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true
        }).Build();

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
            await _producer.ProduceAsync(options.Topic, message, cancellationToken);
        }
        catch (ProduceException<string, string> exception)
        {
            logger.LogError(
                exception,
                "Не удалось отправить событие {EventType} в топик {Topic}",
                entityChangedEvent.EventType,
                options.Topic);
            throw;
        }
    }

    public void Dispose() => _producer.Dispose();
}
