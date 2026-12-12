using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Vet.Infrastructure.Kafka;

/// <summary>
/// Методы регистрации Kafka-инфраструктуры
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует Kafka consumer как фоновую службу
    /// </summary>
    /// <param name="services">Коллекция служб приложения</param>
    /// <returns>Обновлённая коллекция служб</returns>
    public static IServiceCollection AddKafkaConsumer(this IServiceCollection services)
    {
        services.AddSingleton<IProducer<Null, byte[]>>(serviceProvider =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var bootstrapServers = configuration.GetConnectionString("kafka")
                ?? configuration["Kafka:BootstrapServers"]
                ?? "localhost:9092";
            return new ProducerBuilder<Null, byte[]>(new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                Acks = Acks.All,
                MessageSendMaxRetries = 5,
                RetryBackoffMs = 1000
            })
            .SetLogHandler((_, _) => { })
            .Build();
        });
        services.AddHostedService<KafkaAppointmentConsumer>();
        return services;
    }
}
