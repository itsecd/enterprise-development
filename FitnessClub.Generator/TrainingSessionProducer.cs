using System.Text.Json;
using Bogus;
using Confluent.Kafka;
using FitnessClub.Contracts;
using FitnessClub.Contracts.Dtos.TrainingSessions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Generator;

/// <summary>
/// Генерирует записи на занятия и отправляет их в Kafka.
/// </summary>
/// <param name="producer">Отправитель сообщений Kafka.</param>
/// <param name="logger">Журнал отправки записей на занятия.</param>
public sealed class TrainingSessionProducer(
    IProducer<string, string> producer,
    ILogger<TrainingSessionProducer> logger) : BackgroundService
{
    /// <summary>
    /// Генератор записей с идентификаторами из начальных данных фитнес-клуба.
    /// </summary>
    private readonly Faker<CreateTrainingSessionDto> _faker = new Faker<CreateTrainingSessionDto>()
        .RuleFor(session => session.ClientId, faker => faker.Random.Int(1, 10))
        .RuleFor(session => session.TrainerId, faker => faker.Random.Int(11, 20))
        .RuleFor(session => session.GymId, faker => faker.Random.Int(1, 10))
        .RuleFor(session => session.StartsAt, faker =>
            DateTime.UtcNow.Date.AddDays(faker.Random.Int(1, 30)).AddHours(faker.Random.Int(4, 16)))
        .RuleFor(session => session.EndsAt, (_, session) => session.StartsAt.AddHours(1))
        .RuleFor(session => session.IsTrial, faker => faker.Random.Bool());

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var session = _faker.Generate();
            var message = new Message<string, string>
            {
                Key = Guid.NewGuid().ToString("N"),
                Value = JsonSerializer.Serialize(session, JsonSerializerOptions.Web)
            };

            var result = await producer.ProduceAsync(KafkaTopics.TrainingSessions, message, stoppingToken);
            logger.LogInformation("Запись на занятие отправлена в Kafka, позиция {Position}.",
                result.TopicPartitionOffset);

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
}
