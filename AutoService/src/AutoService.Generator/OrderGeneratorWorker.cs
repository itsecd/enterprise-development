using AutoService.Generator.Generation;
using AutoService.Generator.Messaging;
using AutoService.Generator.Options;
using AutoService.Generator.ReferenceData;
using Microsoft.Extensions.Options;
using NATS.Client.Core;

namespace AutoService.Generator;

/// <summary>
/// Фоновая служба: по таймеру генерирует заказы и отправляет их серверу через NATS,
/// пока не отправит заданное количество
/// </summary>
/// <param name="referenceData">Клиент API для загрузки автомобилей, механиков и видов работ</param>
/// <param name="faker">Генератор заказов</param>
/// <param name="publisher">Отправка заказов в брокер</param>
/// <param name="options">Настройки генератора</param>
/// <param name="logger">Логгер</param>
public class OrderGeneratorWorker(
    ReferenceDataClient referenceData,
    OrderFaker faker,
    IOrderPublisher publisher,
    IOptions<GeneratorOptions> options,
    ILogger<OrderGeneratorWorker> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        await PrepareStreamAsync(settings, stoppingToken);

        var sent = 0;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.IntervalSeconds));

        while (sent < settings.TotalLimit)
        {
            try
            {
                var data = await referenceData.LoadAsync(stoppingToken);
                var orders = faker.Generate(data, Math.Min(settings.BatchSize, settings.TotalLimit - sent),
                    DateTimeOffset.UtcNow);
                if (orders.Count == 0)
                {
                    logger.LogWarning("Не из чего собрать заказы: в API нет автомобилей "
                        + "или механиков, для специализации которых есть виды работ");
                }

                foreach (var order in orders)
                {
                    await publisher.PublishAsync(order, stoppingToken);
                    sent++;
                }

                logger.LogInformation("Отправлено заказов: {Sent} из {Limit}", sent, settings.TotalLimit);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // Ошибка одной пачки не останавливает генератор: следующая попытка будет по таймеру
                logger.LogError(exception, "Не удалось сгенерировать или отправить пачку заказов");
            }

            if (sent >= settings.TotalLimit || !await timer.WaitForNextTickAsync(stoppingToken))
            {
                break;
            }
        }

        logger.LogInformation("Генерация завершена, всего отправлено заказов: {Sent}", sent);
    }

    /// <summary>
    /// Создаёт поток JetStream. Пока брокер недоступен, повторяет попытки с паузой
    /// </summary>
    /// <param name="settings">Настройки генератора</param>
    /// <param name="stoppingToken">Токен остановки службы</param>
    private async Task PrepareStreamAsync(GeneratorOptions settings, CancellationToken stoppingToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await publisher.EnsureStreamAsync(stoppingToken);
                return;
            }
            catch (Exception exception) when (exception is NatsException or TimeoutException)
            {
                logger.LogWarning(exception, "NATS недоступен, попытка подключения {Attempt}. Повтор через {Delay} с",
                    attempt, settings.RetryDelaySeconds);
                await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelaySeconds), stoppingToken);
            }
        }
    }
}
