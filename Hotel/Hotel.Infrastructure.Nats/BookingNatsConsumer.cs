using Hotel.Application.Contracts.Bookings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream.Models;
using NATS.Client.Serializers.Json;
using NATS.Net;

namespace Hotel.Infrastructure.Nats;

/// <summary>
/// Принимает пакеты бронирований из NATS JetStream
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="scopeFactory">Создаёт область DI для получения сервиса бронирований</param>
/// <param name="configuration">Настройки NATS</param>
/// <param name="logger">Логгер</param>
public class BookingNatsConsumer(INatsConnection connection, IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<BookingNatsConsumer> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var streamName = configuration["Nats:StreamName"]
            ?? throw new InvalidOperationException("Не задан параметр Nats:StreamName");

        var subjectName = configuration["Nats:SubjectName"]
            ?? throw new InvalidOperationException("Не задан параметр Nats:SubjectName");

        var context = connection.CreateJetStreamContext();
        await context.CreateOrUpdateStreamAsync(new StreamConfig(streamName, [subjectName]), stoppingToken);

        var consumer = await context.CreateOrUpdateConsumerAsync(
            streamName,
            new ConsumerConfig("hotel-api-bookings")
            {
                FilterSubject = subjectName,
                AckPolicy = ConsumerConfigAckPolicy.Explicit
            },
            stoppingToken);

        await foreach (var message in consumer.ConsumeAsync(NatsJsonSerializer<CreateBookingDto[]>.Default, cancellationToken: stoppingToken))
        {
            if (message.Data is not { } batch)
            {
                logger.LogWarning("Получен некорректный пакет бронирований");
                await message.AckTerminateAsync(cancellationToken: stoppingToken);
                continue;
            }

            await using var scope = scopeFactory.CreateAsyncScope();
            var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

            foreach (var booking in batch)
            {
                try
                {
                    await bookingService.Create(booking, stoppingToken);
                }
                catch (ArgumentException exception)
                {
                    logger.LogWarning("Бронирование отклонено: {Reason}", exception.Message);
                }
            }

            await message.AckAsync(cancellationToken: stoppingToken);
            logger.LogInformation("Пакет бронирований обработан");
        }
    }
}