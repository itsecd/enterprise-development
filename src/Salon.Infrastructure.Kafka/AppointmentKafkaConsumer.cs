using System.ComponentModel.DataAnnotations;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Salon.Contracts.Dtos;
using Salon.Contracts.Interfaces;

namespace Salon.Infrastructure.Kafka;

/// <summary>
/// Фоновая служба: читает пачки записей из топика Kafka
/// и передаёт каждую запись в сервис записей для сохранения.
/// Ошибки Kafka не останавливают приложение: API продолжает отвечать на запросы
/// </summary>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="consumer">Потребитель Kafka</param>
/// <param name="scopeFactory">Фабрика областей для получения сервиса записей</param>
/// <param name="logger">Логгер</param>
public class AppointmentKafkaConsumer(
    IConfiguration configuration,
    IConsumer<Null, IList<CreateAppointmentDto>> consumer,
    IServiceScopeFactory scopeFactory,
    ILogger<AppointmentKafkaConsumer> logger) : BackgroundService
{
    private readonly string _topicName = configuration["Kafka:TopicName"]
        ?? throw new KeyNotFoundException("В конфигурации не задано имя топика Kafka:TopicName");

    /// <summary>
    /// Пауза перед повторной попыткой чтения после ошибки
    /// </summary>
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Цикл работы службы: дождаться сообщения, сохранить записи из него, ждать следующее
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Ожидание сообщения блокирует поток, поэтому сразу освобождаем поток запуска приложения
        await Task.Yield();

        try
        {
            consumer.Subscribe(_topicName);
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Потребитель подписан на топик {Topic}", _topicName);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (result?.Message?.Value is null)
                        continue;

                    if (logger.IsEnabled(LogLevel.Information))
                    {
                        logger.LogInformation("Получена пачка из {Count} записей из топика {Topic} (партиция {Partition}, смещение {Offset})",
                            result.Message.Value.Count, result.Topic, result.Partition.Value, result.Offset.Value);
                    }

                    await SaveBatchAsync(result.Message.Value, stoppingToken);
                    consumer.Commit(result);
                }
                catch (ConsumeException exception) when (!exception.Error.IsFatal)
                {
                    logger.LogWarning("Не удалось прочитать сообщение из топика {Topic}: {Reason}. Повтор через {Delay} с",
                        _topicName, exception.Error.Reason, _retryDelay.TotalSeconds);

                    await Task.Delay(_retryDelay, stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Чтение из топика {Topic} остановлено", _topicName);
            }
        }
        catch (Exception exception)
        {
            // Необработанное исключение фоновой службы остановило бы всё приложение,
            // поэтому прекращаем только чтение из Kafka
            logger.LogError(exception, "Чтение из топика {Topic} прекращено из-за ошибки, записи из Kafka больше не принимаются", _topicName);
        }
        finally
        {
            consumer.Close();
        }
    }

    /// <summary>
    /// Сохраняет записи из пачки по одной.
    /// Запись, не прошедшая проверку, пропускается с записью в лог и не мешает остальным
    /// </summary>
    /// <param name="batch">Пачка записей</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private async Task SaveBatchAsync(IList<CreateAppointmentDto> batch, CancellationToken cancellationToken)
    {
        // Сервис записей и контекст базы живут в пределах области, поэтому на каждую пачку создаём свою
        await using var scope = scopeFactory.CreateAsyncScope();
        var appointmentService = scope.ServiceProvider.GetRequiredService<IAppointmentService>();

        var saved = 0;
        var skipped = 0;

        try
        {
            foreach (var appointment in batch)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await appointmentService.CreateAsync(appointment);
                    saved++;
                }
                catch (ValidationException exception)
                {
                    logger.LogWarning("Запись пропущена: {Reason}. Клиент {ClientId}, мастер {MasterId}, услуга {ServiceId}",
                        exception.Message, appointment.ClientId, appointment.MasterId, appointment.ServiceId);
                    skipped++;
                }
            }

            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Пачка обработана: сохранено {Saved}, пропущено {Skipped}", saved, skipped);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Ошибка при сохранении пачки: сохранено {Saved} из {Count} записей", saved, batch.Count);
        }
    }
}