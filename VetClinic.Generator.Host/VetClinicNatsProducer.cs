using NATS.Client.Core;
using NATS.Net;
using System.Text.Json;
using VetClinic.Application.Contracts.Appointments;
using VetClinic.Generator.Services;

namespace VetClinic.Generator.Host;

/// <summary>
/// Имплементация для отправки контрактов через поток NATS JetStream
/// </summary>
/// <param name="configuration">Конфигурация</param>
/// <param name="connection">Подключение к брокеру сообщений</param>
/// <param name="logger">Логгер</param>
public class VetClinicNatsProducer(
    IConfiguration configuration,
    INatsConnection connection,
    ILogger<VetClinicNatsProducer> logger) : IProducerService
{
    private readonly string _streamName = configuration.GetSection("Nats")["StreamName"]
        ?? throw new KeyNotFoundException("StreamName section of Nats is missing");

    private readonly string _subjectName = configuration.GetSection("Nats")["SubjectName"]
        ?? throw new KeyNotFoundException("SubjectName section of Nats is missing");

    public async Task SendBatchAsync(
        List<AppointmentCreateUpdateDto> items,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await connection.ConnectAsync();
            var context = connection.CreateJetStreamContext();

            await context.CreateOrUpdateStreamAsync(
                new NATS.Client.JetStream.Models.StreamConfig(_streamName, [_subjectName]),
                cancellationToken);

            logger.LogInformation("Установлен стрим {Stream} с темой {Subject}", _streamName, _subjectName);

            var payload = JsonSerializer.SerializeToUtf8Bytes(items);
            await context.PublishAsync(_subjectName, payload, cancellationToken: cancellationToken);

            logger.LogInformation("Отправлена пачка из {Count} контрактов в {Subject} поток {Stream}",
                items.Count, _subjectName, _streamName);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка при отправке пачки из {Count} контрактов в {Stream}/{Subject}",
                items.Count, _streamName, _subjectName);
            throw;
        }
    }
}