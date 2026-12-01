using FitnessGym.Api.Generation;
using FitnessGym.Contracts.Interfaces;
using FitnessGym.Infrastructure.PostgreSql.Generation;

namespace FitnessGym.Api.Extensions;

public static class GenerationServiceCollectionExtensions
{
    public static IServiceCollection AddGeneratedDataConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IGeneratedDataImporter, PostgreSqlGeneratedDataImporter>();
        if (configuration.GetValue("RabbitMq:Enabled", true))
        {
            services.AddOptions<RabbitMqConsumerOptions>()
                .BindConfiguration("RabbitMq").ValidateDataAnnotations().ValidateOnStart();
            services.AddSingleton<GeneratedDataConsumer>();
            services.AddHostedService(provider => provider.GetRequiredService<GeneratedDataConsumer>());
            services.AddHealthChecks().AddCheck<GeneratedDataConsumer>("rabbitmq-consumer");
        }
        return services;
    }
}
