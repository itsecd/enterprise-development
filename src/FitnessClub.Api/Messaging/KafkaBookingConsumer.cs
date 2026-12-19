using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dto;
using FitnessClub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using FitnessClub.Infrastructure.SqlServer;

namespace FitnessClub.Api.Messaging;

/// <summary>
/// Фоновый consumer Kafka: читает контракты записей из топика
/// <c>fitnessclub-bookings</c> (куда их публикует сервис генерации), проверяет
/// существование связанных клиента и тренера и сохраняет записи в SQL Server.
/// Обработка идемпотентна по <c>Booking.Id</c>; offset подтверждается после
/// успешной транзакции БД. Повторяются только временные сбои (например, БД);
/// фатальные сообщения — нечитаемый JSON и записи без существующих клиента/тренера —
/// пропускаются сразу (offset коммитится) с ошибкой в журнале, чтобы одно плохое
/// сообщение не блокировало партицию и не расходовало попытки.
/// </summary>
public sealed class KafkaBookingConsumer(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    ILogger<KafkaBookingConsumer> logger) : BackgroundService
{
    private const int MaxAttempts = 5;
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrap = configuration.GetConnectionString("kafka")
            ?? throw new InvalidOperationException(
                "Не задана строка подключения ConnectionStrings:kafka. " +
                "Запускайте API через Aspire или задайте переменную ConnectionStrings__kafka.");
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
            ConsumeResult<string, string>? result;
            try
            {
                result = consumer.Consume(stoppingToken);
            }
            catch (ConsumeException ex)
            {
                logger.LogWarning(ex, "Ошибка чтения сообщения Kafka.");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                continue;
            }
            catch (KafkaException ex)
            {
                logger.LogWarning(ex, "Kafka временно недоступна. Повторное чтение через 3 секунды.");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
                continue;
            }

            if (result?.Message?.Value is null)
                continue;

            await ProcessMessageAsync(consumer, result, stoppingToken);
        }
    }

    /// <summary>
    /// Обрабатывает одно сообщение: десериализует контракт и пытается сохранить его
    /// в БД. После <see cref="MaxAttempts"/> безуспешных попыток сообщение пропускается
    /// (offset коммитится) с ошибкой в журнале — чтобы плохая запись не блокировала партицию.
    /// </summary>
    private async Task ProcessMessageAsync(
        IConsumer<string, string> consumer, ConsumeResult<string, string> result, CancellationToken stoppingToken)
    {
        BookingImportDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<BookingImportDto>(result.Message.Value, _jsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Не удалось десериализовать сообщение Kafka (offset {Offset}). Пропускаю.", result.Offset);
            consumer.Commit(result);
            return;
        }

        if (dto is null || dto.Id == Guid.Empty)
        {
            logger.LogWarning("Пустой контракт в сообщении Kafka (offset {Offset}). Пропускаю.", result.Offset);
            consumer.Commit(result);
            return;
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<FitnessClubDbContext>();

                if (await db.Bookings.AnyAsync(x => x.Id == dto.Id, stoppingToken))
                {
                    // Идемпотентность: запись уже существует (повторная доставка) — подтверждаем offset.
                    consumer.Commit(result);
                    return;
                }

                var clientExists = await db.Clients.AnyAsync(x => x.Id == dto.ClientId, stoppingToken);
                var trainerExists = await db.Trainers.AnyAsync(x => x.Id == dto.TrainerId, stoppingToken);
                if (!clientExists || !trainerExists)
                {
                    // Фатальная ошибка домена: запись ссылается на несуществующего клиента/тренера.
                    // Повтор не изменит результат, поэтому сообщение пропускается сразу,
                    // не расходуя MaxAttempts (они нужны для временных сбоев, например БД).
                    logger.LogError(
                        "Не найдены клиент/тренер для записи {BookingId} (client={ClientId}, trainer={TrainerId}, offset {Offset}). Пропускаю сообщение.",
                        dto.Id, dto.ClientId, dto.TrainerId, result.Offset);
                    consumer.Commit(result);
                    return;
                }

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

                consumer.Commit(result);
                logger.LogInformation("Сохранена запись {BookingId} из Kafka (offset {Offset}).", dto.Id, result.Offset);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (attempt < MaxAttempts)
            {
                var wait = TimeSpan.FromSeconds(Math.Min(30, Math.Pow(2, attempt - 1)));
                logger.LogWarning(ex,
                    "Не удалось сохранить запись {BookingId} (попытка {Attempt}/{Max}). Повтор через {Delay} с.; offset не подтверждён.",
                    dto.Id, attempt, MaxAttempts, wait.TotalSeconds);
                await Task.Delay(wait, stoppingToken);
            }
            catch (Exception ex)
            {
                // Все попытки исчерпаны: пропускаем сообщение, чтобы не блокировать партицию.
                logger.LogError(ex,
                    "Запись {BookingId} не сохранена после {Max} попыток. Пропускаю сообщение (offset {Offset} коммитится).",
                    dto.Id, MaxAttempts, result.Offset);
                consumer.Commit(result);
            }
        }
    }
}
