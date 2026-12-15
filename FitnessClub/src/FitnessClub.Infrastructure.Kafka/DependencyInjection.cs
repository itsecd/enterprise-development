using FitnessClub.Contracts.Interfaces;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafka(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(KafkaOptions.FromConfiguration(configuration));
        return services;
    }

    public static IServiceCollection AddKafkaPublisher<TDto>(
        this IServiceCollection services,
        string streamName)
    {
        services.AddSingleton<IEntityEventPublisher<TDto>>(serviceProvider =>
        {
            var connection = serviceProvider.GetRequiredService<KafkaConnectionOptions>();
            var producerOptions = serviceProvider.GetRequiredService<KafkaProducerOptions>();
            var catalog = serviceProvider.GetRequiredService<KafkaTopicCatalog>();

            var stream = catalog.GetStream(streamName);
            return new KafkaEntityEventPublisher<TDto>(
                connection,
                producerOptions,
                stream.Main.Name,
                serviceProvider.GetRequiredService<
                    ILogger<KafkaEntityEventPublisher<TDto>>>());
        });
        return services;
    }

    public static IServiceCollection AddKafkaConsumer<TDto, THandler>(
        this IServiceCollection services)
        where THandler : class, IEntityEventHandler<TDto>
    {
        services.AddSingleton<THandler>();
        services.AddSingleton<IEntityEventHandler<TDto>>(
            serviceProvider => serviceProvider.GetRequiredService<THandler>());
        services.AddHostedService<KafkaConsumerWorker<TDto>>();
        return services;
    }
}