using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafkaConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddSingleton(
            KafkaConfigurationLoader.LoadConnection(configuration));
        services.AddSingleton(
            KafkaConfigurationLoader.LoadCatalog(configuration));
        return services;
    }

    public static IServiceCollection AddEntityEventPublisher<TDto>(
        this IServiceCollection services,
        string streamName)
    {
        services.AddSingleton<IEntityEventPublisher<TDto>>(serviceProvider =>
        {
            var stream = serviceProvider.GetRequiredService<KafkaTopicCatalog>().GetStream(streamName);
            return new KafkaEntityEventPublisher<TDto>(
                serviceProvider.GetRequiredService<IProducer<string, string>>(),
                stream.Main.Name,
                serviceProvider.GetRequiredService<ILogger<KafkaEntityEventPublisher<TDto>>>());
        });
        return services;
    }

    public static IHostApplicationBuilder AddEntityEventConsumer<TDto, THandler>(
    this IHostApplicationBuilder builder,
    string streamName)
    where THandler : class, IEntityEventHandler<TDto>
    {
        builder.AddKeyedKafkaConsumer<string, string>(
            streamName,
            configureSettings: settings =>
            {
                settings.ConnectionString = builder.Configuration.GetConnectionString("kafka");
                settings.Config.GroupId = builder.Configuration
                [
                    $"Kafka:Streams:{streamName}:Consumer:GroupId"
                ];
            });
        var services = builder.Services;
        services.AddSingleton<IEntityEventHandler<TDto>, THandler>();
        services.TryAddSingleton<KafkaFailurePublisher>();
        services.AddHostedService(serviceProvider =>
        {
            var stream = serviceProvider
                .GetRequiredService<KafkaTopicCatalog>()
                .GetStream(streamName);
            return new KafkaConsumerWorker<TDto>(
                serviceProvider.GetRequiredKeyedService<IConsumer<string, string>>(streamName),
                stream,
                serviceProvider.GetRequiredService<ILogger<KafkaConsumerWorker<TDto>>>(),
                serviceProvider.GetRequiredService<IEntityEventHandler<TDto>>(),
                serviceProvider.GetRequiredService<KafkaFailurePublisher>());
        });

        return builder;
    }
    public static IServiceCollection AddKafkaTopicInitializer(this IServiceCollection services)
    {
        services.AddSingleton<KafkaTopicInitializer>();
        return services;
    }
}