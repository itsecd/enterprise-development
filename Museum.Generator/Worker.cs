using Microsoft.Extensions.Options;

namespace Museum.Generator;

/// <summary>
/// Периодически создаёт билеты
/// </summary>
public sealed class Worker(
    TicketContractGenerator generator,
    IOptions<GeneratorOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    /// <summary>
    /// Создаёт билеты, пока приложение не остановят
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var contract = generator.Generate();

            logger.LogInformation(
                "Билет: экскурсия {TourId}, {Name}, {Phone}, {BirthDate:d}, {Type}, {Price}",
                contract.TourId,
                contract.VisitorFullName,
                contract.VisitorPhone,
                contract.VisitorBirthDate,
                contract.Type,
                contract.Price);

            await Task.Delay(options.Value.IntervalMilliseconds, stoppingToken);
        }
    }
}
