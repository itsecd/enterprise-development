using FoodDelivery.Generator.Generation;
using FoodDelivery.Generator.Messaging;
using FoodDelivery.Generator.Options;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator.Services;

/// <summary>
/// Фоновая служба генерации и отправки заказов
/// </summary>
public sealed class OrderGeneratorService(
    IOptions<GeneratorOptions> options,
    IOrderProducer producer,
    ILogger<OrderGeneratorService> logger)
    : BackgroundService
{
    /// <summary>
    /// Генерирует заказы пачками и отправляет их в NATS
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var settings = options.Value;

        logger.LogInformation(
            "Генератор запущен. " +
            "Всего заказов: {Total}. " +
            "Размер пачки: {BatchSize}. " +
            "Интервал: {WaitTime} секунд",
            settings.PayloadLimit,
            settings.BatchSize,
            settings.WaitTime);

        var sent = 0;

        try
        {
            while (sent < settings.PayloadLimit &&
                   !stoppingToken.IsCancellationRequested)
            {
                var count = Math.Min(
                    settings.BatchSize,
                    settings.PayloadLimit - sent);

                var batch = OrderGenerator.Generate(count);

                await producer.SendAsync(
                    batch,
                    stoppingToken);

                sent += batch.Count;

                logger.LogInformation(
                    "Отправлено заказов: {Sent}/{Total}",
                    sent,
                    settings.PayloadLimit);

                if (sent < settings.PayloadLimit)
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(
                            settings.WaitTime),
                        stoppingToken);
                }
            }

            logger.LogInformation(
                "Генерация завершена. " +
                "Всего отправлено заказов: {Sent}",
                sent);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation(
                "Генератор остановлен");
        }
    }
}