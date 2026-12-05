using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dto;
using FitnessClub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using FitnessClub.Infrastructure.SqlServer;

namespace FitnessClub.Api.Messaging;

/// <summary>
/// Фоновый consumer Kafka: читает контракты записей из топика
/// <c>fitnessclub-bookings</c>, проверяет существование связанных клиента и тренера,
/// сохраняет записи в SQL Server. Обработка идемпотентна по <c>Booking.Id</c>;
/// offset подтверждается только после успешной транзакции БД.
/// </summary>
public sealed class KafkaBookingConsumer(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    ILogger<KafkaBookingConsumer> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrap = configuration["Kafka:BootstrapServers"] ?? configuration.GetConnectionString("kafka") ?? "localhost:9092";
        var topic = configuration["Kafka:Topic"] ?? "fitnessclub-bookings";
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = bootstrap,
            GroupId = "fitnessclub-api-booking-storage",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            AllowAutoCreateTopics = true
        }).Build();

        var delay = TimeSpan.FromSeconds(1);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                consumer.Subscribe(topic);
                logger.LogInformation("Kafka consumer подписан на {Topic} ({Bootstrap}).", topic, bootstrap);
                delay = TimeSpan.FromSeconds(1);
                break;
            }
            catch (KafkaException ex)
            {
                logger.LogWarning(ex, "Не удалось подключиться к Kafka. Повтор через {Delay} сек.", delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
                delay = TimeSpan.FromSeconds(Math.Min(30, delay.TotalSeconds * 2));
            }
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                if (result?.Message?.Value is null) continue;
                var envelope = JsonSerializer.Deserialize<BookingMessage>(result.Message.Value);
                if (envelope is null) { consumer.Commit(result); continue; }

                // Повторяем обработку именно этого сообщения до успешной записи в SQL.
                // Offset не подтверждается, пока транзакция БД не завершилась успешно.
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await using var scope = scopeFactory.CreateAsyncScope();
                        var db = scope.ServiceProvider.GetRequiredService<FitnessClubDbContext>();
                        var dto = envelope.Booking;
                        var alreadyExists = await db.Bookings.AnyAsync(x => x.Id == dto.Id, stoppingToken);
                        if (!alreadyExists)
                        {
                            var clientExists = await db.Clients.AnyAsync(x => x.Id == dto.ClientId, stoppingToken);
                            var trainerExists = await db.Trainers.AnyAsync(x => x.Id == dto.TrainerId, stoppingToken);
                            if (!clientExists || !trainerExists)
                                throw new InvalidOperationException($"Не найдены клиент/тренер для записи {dto.Id}.");

                            db.Bookings.Add(new Booking
                            {
                                Id = dto.Id,
                                ClientId = dto.ClientId,
                                TrainerId = dto.TrainerId,
                                HallName = dto.HallName,
                                ScheduledAt = dto.ScheduledAt,
                                IsTrial = dto.IsTrial
                            });
                            await db.SaveChangesAsync(stoppingToken);
                        }
                        consumer.Commit(result);
                        break;
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        logger.LogError(ex, "Не удалось сохранить запись {BookingId}. Повтор через 5 секунд; offset не подтверждён.", envelope.Booking.Id);
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                }
            }
            catch (ConsumeException ex)
            {
                logger.LogWarning(ex, "Ошибка чтения сообщения Kafka.");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (KafkaException ex)
            {
                logger.LogWarning(ex, "Kafka временно недоступна. Повторное чтение через 3 секунды.");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Ошибка обработки сообщения Kafka. Offset не подтверждён.");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
