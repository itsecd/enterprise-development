using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BeautySalon.Contracts.Appointments;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Client.Serializers.Json;
using NATS.Net;

namespace BeautySalon.Infrastructure.Nats;

internal sealed class GeneratedAppointmentConsumer(
    INatsClient nats,
    IServiceScopeFactory scopes,
    ILogger<GeneratedAppointmentConsumer> logger) : BackgroundService
{
    private static readonly NatsJsonSerializer<GeneratedAppointment> _serializer = new(new JsonSerializerOptions(JsonSerializerDefaults.Web));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var context = nats.CreateJetStreamContext();
        var stream = await context.CreateOrUpdateStreamAsync(
            new StreamConfig(GeneratedAppointment.StreamName, [GeneratedAppointment.Subject])
            {
                MaxAge = TimeSpan.FromDays(7)
            },
            stoppingToken);

        var consumer = await stream.CreateOrUpdateConsumerAsync(
            new ConsumerConfig(GeneratedAppointment.ConsumerName)
            {
                FilterSubject = GeneratedAppointment.Subject,
                AckPolicy = ConsumerConfigAckPolicy.Explicit,
                AckWait = TimeSpan.FromSeconds(60),
                MaxDeliver = 5,
                MaxAckPending = 1
            },
            stoppingToken);

        await foreach (var message in consumer.ConsumeAsync(_serializer,
            cancellationToken: stoppingToken))
        {
            try
            {
                await ProcessAsync(message, stoppingToken);
            }
            catch (NatsException exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Ошибка подтверждения сообщения JetStream");
            }
        }
    }

    private async Task ProcessAsync(INatsJSMsg<GeneratedAppointment> message, CancellationToken cancellationToken)
    {
        if (message.Error is not null || message.Data is not { } data)
        {
            logger.LogWarning(message.Error, "Получено некорректное сообщение о записи");
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
            return;
        }

        bool created;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var appointments = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
            created = await appointments.ImportAsync(data, cancellationToken);
        }
        catch (Exception exception) when (exception is ValidationException or ArgumentException or
            KeyNotFoundException or AppointmentConflictException)
        {
            logger.LogWarning(exception, "Запись из сообщения {MessageId} отклонена", data.MessageId);
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
            return;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Ошибка сохранения записи из сообщения {MessageId}. JetStream повторит доставку", data.MessageId);
            return;
        }

        await message.AckAsync(cancellationToken: cancellationToken);
        if (created)
        {
            logger.LogInformation("Сохранена запись из сообщения {MessageId}", data.MessageId);
        }
    }
}
