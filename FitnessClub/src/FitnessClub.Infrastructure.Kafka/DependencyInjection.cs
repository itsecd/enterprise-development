using FitnessClub.Contracts.Interfaces;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration)
{
    ArgumentNullException.ThrowIfNull(configuration);
    services.AddSingleton(
        KafkaConfigurationLoader.LoadConnection(configuration));
    services.AddSingleton(
        KafkaConfigurationLoader.LoadProducer(configuration));
    services.AddSingleton(
        KafkaConfigurationLoader.LoadCatalog(configuration));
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
        this IServiceCollection services,
        string streamName)
        where THandler : class, IEntityEventHandler<TDto>
    {
        services.AddSingleton<IEntityEventHandler<TDto>, THandler>();

        services.TryAddSingleton<KafkaFailurePublisher>();
        services.AddHostedService(serviceProvider =>
        {
            var catalog = serviceProvider.GetRequiredService<KafkaTopicCatalog>();
            
            var stream = catalog.GetStream(streamName);
            return new KafkaConsumerWorker<TDto>(
                serviceProvider.GetRequiredService<KafkaConnectionOptions>(),
                stream,
                serviceProvider.GetRequiredService<ILogger<KafkaConsumerWorker<TDto>>>(),
                serviceProvider.GetRequiredService<IEntityEventHandler<TDto>>(),
                serviceProvider.GetRequiredService<KafkaFailurePublisher>());
        });
        return services;
    }
    public static IServiceCollection AddKafkaTopicInitializer(this IServiceCollection services)
    {
        services.AddSingleton<KafkaTopicInitializer>();
        return services;
    }
}