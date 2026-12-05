using Hotel.Application.Contracts.Bookings;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;
using System.Text.Json;

namespace Hotel.Generator.Nats.Host;

/// <summary>
/// Отправляет пакеты бронирований в NATS JetStream
/// </summary>
/// <param name="configuration">Настройки NATS</param>
/// <param name="connection">Подключение к NATS</param>
/// <param name="logger">Логгер</param>
public class BookingNatsProducer(IConfiguration configuration, INatsConnection connection, ILogger<BookingNatsProducer> logger) : IProducerService
{
    private readonly string _streamName = configuration["Nats:StreamName"]
        ?? throw new InvalidOperationException("Не задан параметр Nats:StreamName");

    private readonly string _subjectName = configuration["Nats:SubjectName"]
        ?? throw new InvalidOperationException("Не задан параметр Nats:SubjectName");

    private readonly INatsJSContext _jetStream = connection.CreateJetStreamContext();

    /// <inheritdoc/>
    public async Task SendAsync(IReadOnlyList<CreateBookingDto> batch, CancellationToken cancellationToken)
    {
        await _jetStream.CreateOrUpdateStreamAsync(new StreamConfig(_streamName, [_subjectName]), cancellationToken);

        var payload = JsonSerializer.SerializeToUtf8Bytes(batch);
        var ack = await _jetStream.PublishAsync(_subjectName, payload, serializer: NatsRawSerializer<byte[]>.Default, cancellationToken: cancellationToken);

        ack.EnsureSuccess();
        logger.LogInformation("Отправлено в NATS бронирований: {Count}", batch.Count);
    }
}