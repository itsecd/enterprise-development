using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FitnessClub.Infrastructure.Kafka;

/// <summary>
/// Методы подключения Kafka к серверу фитнес-клуба.
/// </summary>
public static class KafkaExtensions
{
    /// <summary>
    /// Зарегистрировать обработчик записей на занятия из Kafka.
    /// </summary>
    /// <param name="builder">Билдер приложения.</param>
    public static void AddTrainingSessionConsumer(this IHostApplicationBuilder builder)
    {
        var kafka = builder.Configuration.GetConnectionString("kafka");
        if (string.IsNullOrWhiteSpace(kafka))
        {
            throw new InvalidOperationException("Укажите строку подключения к Kafka.");
        }

        builder.Services.AddSingleton(new ConsumerConfig
        {
            BootstrapServers = kafka,
            GroupId = "fitnessclub-api",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            AllowAutoCreateTopics = true,
            ReconnectBackoffMs = 1000,
            ReconnectBackoffMaxMs = 10000
        });
        builder.Services.AddHostedService<TrainingSessionConsumer>();
    }
}
