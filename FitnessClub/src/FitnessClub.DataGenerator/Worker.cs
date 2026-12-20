using FitnessClub.DataGenerator.Clients;
using FitnessClub.DataGenerator.Generators;
using FitnessClub.Infrastructure.Kafka;

namespace FitnessClub.DataGenerator;

public sealed class Worker(
    BookingGenerator generator,
    FitnessClubApiClient apiClient,
    KafkaBookingPublisher publisher,
    IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(configuration.GetValue("Generator:IntervalSeconds", 5));
        using var timer = new PeriodicTimer(interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var ids = await apiClient.TryGetIdsAsync(stoppingToken);
            if (ids is null)
                continue;

            var booking = generator.Generate(ids.Clients, ids.Trainers, ids.Halls);
            await publisher.PublishAsync(booking, stoppingToken);
        }
    }
}
