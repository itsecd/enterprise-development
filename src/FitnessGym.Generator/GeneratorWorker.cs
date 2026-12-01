using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace FitnessGym.Generator;

public sealed class GeneratorWorker(
    ClubDataGenerator generator,
    RabbitMqBatchPublisher publisher,
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        for (var sent = 0; settings.BatchCount == 0 || sent < settings.BatchCount; sent++)
        {
            var batch = generator.CreateBatch(settings.BatchSize, DateTime.Now);
            await publisher.PublishAsync(batch, stoppingToken);
            if (settings.BatchCount == 0 || sent + 1 < settings.BatchCount)
            {
                await Task.Delay(TimeSpan.FromSeconds(settings.IntervalSeconds), stoppingToken);
            }
        }
        lifetime.StopApplication();
    }
}
