using BeautySalon.Generator.Domain;
using BeautySalon.Generator.Infrastructure;
using BeautySalon.Generator.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BeautySalon.Generator.Application;

/// <summary>
/// Фоновая служба, которая генерирует записи по заданным параметрам
/// </summary>
/// <param name="options">Параметры генерации</param>
/// <param name="scopeFactory">Фабрика скоупов</param>
/// <param name="logger">Логгер</param>
public class AppointmentGeneratorService(
    IOptions<GeneratorOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<AppointmentGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        logger.LogInformation("Начинаем отправку {total} записей пачками по {batch} с интервалом {time} с",
            settings.PayloadLimit, settings.BatchSize, settings.WaitTime);

        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();

        var counter = 0;
        while (counter < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var batch = AppointmentGenerator.Generate(Math.Min(settings.BatchSize, settings.PayloadLimit - counter));
            await producer.SendAsync(batch, stoppingToken);
            counter += batch.Count;
            await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), stoppingToken);
        }

        logger.LogInformation("Отправка завершена: отправлено {total} записей", counter);
    }
}
