using FoodDelivery.Generator.Domain;
using FoodDelivery.Generator.Infrastructure;
using FoodDelivery.Generator.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator.Application;

/// <summary>
/// Фоновая служба генерации и отправки заказов
/// </summary>
/// <param name="options">Настройки генератора</param>
/// <param name="scopeFactory">Фабрика для создания scope с зависимостями</param>
/// <param name="logger">Логгер</param>
public class OrderGeneratorService(
    IOptions<GeneratorOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        logger.LogInformation(
            "Генератор запущен: batchSize={BatchSize}, payloadLimit={PayloadLimit}, waitTime={WaitTime}s",
            settings.BatchSize, settings.PayloadLimit, settings.WaitTimeSeconds);

        var sent = 0;
        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();

        while (sent < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var batch = OrderGenerator.GenerateBatch(Math.Min(settings.BatchSize, settings.PayloadLimit - sent));
            await producer.SendAsync(batch, stoppingToken);
            sent += batch.Count;

            logger.LogInformation("Отправлено {Sent}/{Limit} заказов", sent, settings.PayloadLimit);

            if (sent < settings.PayloadLimit)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTimeSeconds), stoppingToken);
        }

        logger.LogInformation("Генератор завершил работу: отправлено {Sent} заказов", sent);
    }
}