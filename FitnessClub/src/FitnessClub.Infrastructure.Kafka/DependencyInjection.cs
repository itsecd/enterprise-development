using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafkaConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<KafkaOptions>()
            .Bind(configuration.GetSection("Kafka"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.BookingTopic) &&
                !string.IsNullOrWhiteSpace(o.DeadLetterTopic) && o.BookingTopic != o.DeadLetterTopic,
                "Укажите два разных топика Kafka.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.ConsumerGroupId),
                "Не указана группа потребителя Kafka.")
            .Validate(o => o.Partitions > 0 && o.ReplicationFactor > 0,
                "Число партиций и фактор репликации должны быть положительными.")
            .Validate(o => o.RetryDelaySeconds is >= 1 and <= 10,
                "Задержка повторной отправки должна быть от 1 до 10 секунд.")
            .ValidateOnStart();
        return services;
    }

    public static void AddKafkaMessageProducer(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<KafkaMessageProducer>();
        builder.AddKafkaProducer<string, string>("kafka", configureSettings: settings =>
        {
            settings.Config.EnableIdempotence = true;
            settings.Config.Acks = Acks.All;
            settings.Config.AllowAutoCreateTopics = false;
            settings.Config.MessageTimeoutMs = 30000;
            settings.Config.TopicMetadataRefreshIntervalMs = 10000;
        });
    }

    public static IServiceCollection AddKafkaTopicInitializer(this IServiceCollection services) =>
        services.AddSingleton<KafkaTopicInitializer>();
}
