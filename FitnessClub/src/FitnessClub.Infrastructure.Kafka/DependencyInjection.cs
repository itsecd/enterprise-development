using FitnessClub.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafka(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(KafkaOptions.FromConfiguration(configuration));
        services.AddSingleton(typeof(IEntityEventPublisher<>), typeof(KafkaEntityEventPublisher<>));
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
