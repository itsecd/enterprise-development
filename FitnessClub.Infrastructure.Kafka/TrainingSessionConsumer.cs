using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Application.Services;
using FitnessClub.Contracts;
using FitnessClub.Contracts.Dtos.TrainingSessions;
using FitnessClub.Infrastructure.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

/// <summary>
/// Получает записи на занятия из Kafka и сохраняет их в базе данных.
/// </summary>
/// <param name="config">Настройки подключения к Kafka.</param>
/// <param name="scopeFactory">Фабрика областей видимости для обработки сообщений.</param>
/// <param name="logger">Журнал обработки записей на занятия.</param>
internal sealed class TrainingSessionConsumer(
    ConsumerConfig config,
    IServiceScopeFactory scopeFactory,
    ILogger<TrainingSessionConsumer> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Ошибка чтения или сохранения занятия. Повтор через 5 секунд.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Читать сообщения и подтверждать их после обработки.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены чтения сообщений.</param>
    /// <returns>Задача обработки сообщений до остановки сервиса.</returns>
    private async Task ConsumeAsync(CancellationToken cancellationToken)
    {
        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(KafkaTopics.TrainingSessions);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var result = consumer.Consume(cancellationToken);
                try
                {
                    await SaveAsync(result, cancellationToken);
                }
                catch (Exception exception) when (exception is JsonException or ValidationException)
                {
                    logger.LogWarning(exception, "Пропущена некорректная запись на занятие, позиция {Position}.",
                        result.TopicPartitionOffset);
                }

                consumer.Commit(result);
            }
        }
        finally
        {
            consumer.Close();
        }
    }

    /// <summary>
    /// Создать запись на занятие по данным сообщения.
    /// </summary>
    /// <param name="result">Полученное сообщение с данными занятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача сохранения записи на занятие.</returns>
    private async Task SaveAsync(ConsumeResult<string, string> result, CancellationToken cancellationToken)
    {
        var value = result.Message.Value ?? string.Empty;
        var dto = JsonSerializer.Deserialize<CreateTrainingSessionDto>(value, JsonSerializerOptions.Web)
            ?? throw new ValidationException("Не указаны данные занятия.");
        Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);

        var messageId = Guid.TryParse(result.Message.Key, out var key)
            ? key.ToString("N")
            : $"{result.Topic}:{result.Partition.Value}:{result.Offset.Value}:{result.Message.Timestamp.UnixTimestampMs}";

        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FitnessClubContext>();
        if (await context.FindAsync<ProcessedMessage>([messageId], cancellationToken) != null)
        {
            logger.LogInformation("Сообщение {MessageId} уже обработано.", messageId);
            return;
        }

        await context.AddAsync(new ProcessedMessage(messageId), cancellationToken);
        var service = scope.ServiceProvider.GetRequiredService<ITrainingSessionService>();
        var session = await service.CreateAsync(dto, cancellationToken);
        logger.LogInformation("Запись на занятие с ID {Id} сохранена.", session.Id);
    }
}
