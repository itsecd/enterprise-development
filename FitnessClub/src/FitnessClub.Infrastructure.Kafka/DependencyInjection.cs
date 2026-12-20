using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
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
            .Validate(o => o.MaxProcessingRetries is >= 0 and <= 10 && o.RetryDelaySeconds is >= 1 and <= 10,
                "Допустимо от 0 до 10 повторов с задержкой от 1 до 10 секунд.")
            .ValidateOnStart();
        return services;
    }

    public static void AddBookingProducer(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaProducer<string, string>("kafka", configureSettings: settings =>
        {
            settings.Config.EnableIdempotence = true;
            settings.Config.Acks = Acks.All;
            settings.Config.AllowAutoCreateTopics = false;
            settings.Config.MessageTimeoutMs = 30000;
        });
    }

    public static IServiceCollection AddKafkaTopicInitializer(this IServiceCollection services) =>
        services.AddSingleton<KafkaTopicInitializer>();
    public static IServiceCollection AddEntityEventPublisher<TDto>(
        this IServiceCollection services, string streamName)
    {
        if (streamName != KafkaStreams.Bookings)
            throw new ArgumentException("Неизвестный поток Kafka.", nameof(streamName));
        return services.AddSingleton<IEntityEventPublisher<TDto>, DisabledEventPublisher<TDto>>();
    }
}
