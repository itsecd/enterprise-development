using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaBookingPublisher(
    KafkaMessageProducer producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaBookingPublisher> logger) : IBookingPublisher
{
    public async Task PublishAsync(BookingEditDto booking, CancellationToken cancellationToken = default)
    {
        var message = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString("N"),
            Value = JsonSerializer.Serialize(booking, JsonSerializerOptions.Web)
        };
        await producer.SendAsync(options.Value.BookingTopic, message, cancellationToken);
        logger.LogInformation("Отправлена заявка {OperationId} клиента {ClientId}", message.Key, booking.ClientId);
    }
}
