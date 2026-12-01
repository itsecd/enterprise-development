using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Vet.Contracts.Dtos;
using Vet.Contracts.Interfaces;

namespace Vet.Infrastructure.Kafka;

/// <summary>
/// Фоновый потребитель сообщений о записях на приём
/// </summary>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="scopeFactory">Фабрика областей зависимостей</param>
/// <param name="logger">Логгер потребителя</param>
public sealed class KafkaAppointmentConsumer(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    IProducer<Null, string> dltProducer,
    ILogger<KafkaAppointmentConsumer> logger) : BackgroundService
{
    private readonly string _bootstrapServers = configuration.GetConnectionString("kafka")
        ?? configuration["Kafka:BootstrapServers"]
        ?? "localhost:9092";
    private readonly string _topic = configuration["Kafka:Topic"] ?? "vet.appointments";
    private readonly string _groupId = configuration["Kafka:ConsumerGroup"] ?? "vet-api";
    private readonly string _dltTopic = configuration["Kafka:DltTopic"] ?? "vet.appointments-dlt";

    /// <summary>
    /// Запускает чтение сообщений из Kafka
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения</param>
    /// <returns>Асинхронная задача чтения сообщений</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Kafka consumer failed. Retrying in 5 seconds");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        using var consumer = new ConsumerBuilder<int, string>(new ConsumerConfig
        {
            BootstrapServers = _bootstrapServers,
            GroupId = _groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        })
        .SetKeyDeserializer(new VetKeyDeserializer())
        .SetLogHandler((_, _) => { })
        .Build();

        consumer.Subscribe(_topic);
        logger.LogInformation("Subscribed to Kafka topic {Topic}", _topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);
                List<AppointmentCreateUpdateDto>? batch;
                try
                {
                    batch = JsonSerializer.Deserialize<List<AppointmentCreateUpdateDto>>(result.Message.Value);
                }
                catch (JsonException exception)
                {
                    await SendToDltAsync(result.Message.Value, exception.Message, stoppingToken);
                    consumer.Commit(result);
                    continue;
                }
                catch (ArgumentNullException exception)
                {
                    await SendToDltAsync(result.Message.Value, exception.Message, stoppingToken);
                    consumer.Commit(result);
                    continue;
                }

                if (batch is null || batch.Count == 0)
                {
                    await SendToDltAsync(result.Message.Value, "Пустой пакет записей", stoppingToken);
                    logger.LogWarning("Skipped empty appointment message at {TopicPartitionOffset}", result.TopicPartitionOffset);
                    consumer.Commit(result);
                    continue;
                }

                using var scope = scopeFactory.CreateScope();
                var service = scope.ServiceProvider
                    .GetRequiredService<IApplicationService<AppointmentDto, AppointmentCreateUpdateDto, int>>();
                foreach (var dto in batch)
                {
                    var validationResults = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, validateAllProperties: true))
                    {
                        await SendToDltAsync(JsonSerializer.Serialize(dto), string.Join("; ", validationResults.Select(error => error.ErrorMessage)), stoppingToken);
                        logger.LogWarning("Skipped invalid appointment in batch at {TopicPartitionOffset}: {Errors}",
                            result.TopicPartitionOffset, string.Join("; ", validationResults.Select(error => error.ErrorMessage)));
                        continue;
                    }

                    try
                    {
                        await service.CreateAsync(dto);
                    }
                    catch (KeyNotFoundException exception)
                    {
                        await SendToDltAsync(JsonSerializer.Serialize(dto), exception.Message, stoppingToken);
                        logger.LogWarning(exception, "Skipped appointment with missing related entity at {TopicPartitionOffset}", result.TopicPartitionOffset);
                    }
                    catch (ArgumentException exception)
                    {
                        await SendToDltAsync(JsonSerializer.Serialize(dto), exception.Message, stoppingToken);
                        logger.LogWarning(exception, "Skipped invalid appointment at {TopicPartitionOffset}", result.TopicPartitionOffset);
                    }
                }
                consumer.Commit(result);
            }
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task SendToDltAsync(string payload, string reason, CancellationToken cancellationToken)
    {
        var message = new Message<Null, string>
        {
            Value = payload,
            Headers = new Headers
            {
                { "dlt-error-reason", System.Text.Encoding.UTF8.GetBytes(reason) }
            }
        };

        try
        {
            var delivery = await dltProducer.ProduceAsync(_dltTopic, message, cancellationToken);
            logger.LogWarning("Message was sent to DLT {DltTopic}, partition {Partition}, offset {Offset}, reason {Reason}",
                _dltTopic, delivery.Partition, delivery.Offset, reason);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to send message to DLT {DltTopic}, reason {Reason}", _dltTopic, reason);
            throw;
        }
    }
}
