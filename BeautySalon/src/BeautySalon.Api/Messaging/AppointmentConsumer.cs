using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BeautySalon.Application.Exceptions;
using BeautySalon.Contracts.Dto;
using BeautySalon.Contracts.Interfaces;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BeautySalon.Api.Messaging;

/// <summary>
/// Получает записи на приём из Kafka и сохраняет их через прикладной сервис.
/// </summary>
public sealed class AppointmentConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<KafkaConsumerOptions> options,
    ILogger<AppointmentConsumer> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var retryDelay = TimeSpan.FromSeconds(settings.RetryDelaySeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(settings, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception error) when (error is KafkaException or IOException or TimeoutException)
            {
                logger.LogWarning(
                    error,
                    "Не удалось подключиться к Kafka или продолжить чтение. Повтор через {Delay} с.",
                    retryDelay.TotalSeconds);
                await Task.Delay(retryDelay, stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(KafkaConsumerOptions settings, CancellationToken stoppingToken)
    {
        WaitForBroker(settings);

        var config = new ConsumerConfig
        {
            BootstrapServers = settings.BootstrapServers,
            GroupId = settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            AllowAutoCreateTopics = true,
            ReconnectBackoffMs = 1_000,
            ReconnectBackoffMaxMs = 10_000,
            SocketKeepaliveEnable = true
        };

        using var consumer = new ConsumerBuilder<string, string>(config)
            .SetErrorHandler((_, error) =>
                logger.LogWarning("Ошибка Kafka у консьюмера: {Reason}", error.Reason))
            .Build();
        consumer.Subscribe(settings.Topic);
        logger.LogInformation("Консьюмер подписался на топик {Topic}.", settings.Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(TimeSpan.FromSeconds(1));
                if (result is null || result.IsPartitionEOF)
                {
                    continue;
                }

                await ProcessAsync(consumer, result, settings, stoppingToken);
            }
        }
        finally
        {
            try
            {
                consumer.Close();
            }
            catch (KafkaException error)
            {
                logger.LogWarning(error, "Не удалось корректно завершить подписку Kafka.");
            }
        }
    }

    private async Task ProcessAsync(
        IConsumer<string, string> consumer,
        ConsumeResult<string, string> result,
        KafkaConsumerOptions settings,
        CancellationToken stoppingToken)
    {
        try
        {
            var appointment = Deserialize(result.Message.Value);
            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
            var created = await service.CreateAsync(appointment, stoppingToken);
            consumer.Commit(result);
            logger.LogInformation(
                "Запись {AppointmentId} сохранена из Kafka ({Partition}:{Offset}).",
                created.Id,
                result.Partition.Value,
                result.Offset.Value);
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or ReferenceNotFoundException)
        {
            logger.LogWarning(
                error,
                "Некорректное сообщение Kafka ({Partition}:{Offset}) пропущено.",
                result.Partition.Value,
                result.Offset.Value);
            consumer.Commit(result);
        }
        catch (DbUpdateException error)
        {
            logger.LogError(
                error,
                "Запись из Kafka ({Partition}:{Offset}) отклонена базой данных и пропущена.",
                result.Partition.Value,
                result.Offset.Value);
            consumer.Commit(result);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception error)
        {
            logger.LogError(
                error,
                "Ошибка сохранения сообщения Kafka ({Partition}:{Offset}). Сообщение будет обработано повторно.",
                result.Partition.Value,
                result.Offset.Value);
            consumer.Seek(result.TopicPartitionOffset);
            await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelaySeconds), stoppingToken);
        }
    }

    private static AppointmentEditDto Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("Пустое сообщение Kafka.");
        }

        var appointment = JsonSerializer.Deserialize<AppointmentEditDto>(json, JsonSerializerOptions.Web)
            ?? throw new InvalidDataException("Сообщение Kafka не содержит запись на приём.");
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(
                appointment,
                new ValidationContext(appointment),
                validationResults,
                validateAllProperties: true))
        {
            throw new InvalidDataException(string.Join("; ", validationResults.Select(r => r.ErrorMessage)));
        }

        return appointment;
    }

    private static void WaitForBroker(KafkaConsumerOptions settings)
    {
        var config = new AdminClientConfig
        {
            BootstrapServers = settings.BootstrapServers,
            SocketTimeoutMs = 10_000,
            ReconnectBackoffMs = 1_000,
            ReconnectBackoffMaxMs = 10_000
        };
        using var admin = new AdminClientBuilder(config).Build();
        admin.GetMetadata(settings.Topic, TimeSpan.FromSeconds(10));
    }
}
