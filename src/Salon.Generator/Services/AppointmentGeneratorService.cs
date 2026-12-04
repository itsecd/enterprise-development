using Microsoft.Extensions.Options;
using Salon.Generator.Generation;
using Salon.Generator.Messaging;
using Salon.Generator.Options;

namespace Salon.Generator.Services;

/// <summary>
/// Фоновая служба: генерирует записи пачками и отправляет их на сервер
/// с заданной паузой, пока не будет отправлено заданное общее количество
/// </summary>
/// <param name="options">Настройки генератора</param>
/// <param name="producer">Отправитель записей</param>
/// <param name="logger">Логгер</param>
public class AppointmentGeneratorService(
    IOptions<GeneratorOptions> options,
    IAppointmentProducer producer,
    ILogger<AppointmentGeneratorService> logger) : BackgroundService
{
    /// <summary>
    /// Цикл работы службы: сгенерировать пачку, отправить, подождать
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        logger.LogInformation("Генератор запущен: всего {Total} записей, по {Batch} в пачке, пауза {Wait} с",
            settings.PayloadLimit, settings.BatchSize, settings.WaitTime);

        var sent = 0;
        while (sent < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var batch = AppointmentGenerator.Generate(Math.Min(settings.BatchSize, settings.PayloadLimit - sent));

            await producer.SendAsync(batch, stoppingToken);
            sent += batch.Count;

            // После последней пачки ждать уже нечего
            if (sent < settings.PayloadLimit)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), stoppingToken);
        }

        logger.LogInformation("Генератор завершил работу: отправлено {Sent} записей", sent);
    }
}
