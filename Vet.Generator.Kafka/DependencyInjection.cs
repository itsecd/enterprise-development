using Confluent.Kafka;
using Vet.Contracts.Dtos;
using Vet.Generator.Application;
using Vet.Generator.Domain;
using Vet.Generator.Kafka.Infrastructure;
using Vet.Generator.Kafka.Infrastructure.Serializers;

namespace Vet.Generator.Kafka;

/// <summary>
/// Методы регистрации генератора и Kafka producer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует генератор записей и Kafka producer
    /// </summary>
    /// <param name="services">Коллекция служб приложения</param>
    /// <param name="configuration">Конфигурация приложения</param>
    /// <returns>Обновлённая коллекция служб</returns>
    public static IServiceCollection AddAppointmentGenerator(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<GeneratorOptions>()
            .Bind(configuration.GetSection("Generator"))
            .ValidateOnStart();
        services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<GeneratorOptions>, GeneratorOptionsValidator>();
        services.Configure<KafkaOptions>(configuration.GetSection("Kafka"));
        services.AddSingleton<GeneratorOptions>(serviceProvider =>
            serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<GeneratorOptions>>().Value);
        services.AddSingleton<IAppointmentFactory, AppointmentFactory>();
        services.AddSingleton<IGeneratorService, GeneratorService>();
        services.AddSingleton<IProducer<int, IList<AppointmentCreateUpdateDto>>>(serviceProvider =>
        {
            var kafkaOptions = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<KafkaOptions>>().Value;
            var bootstrapServers = configuration.GetConnectionString("kafka") ?? kafkaOptions.BootstrapServers;
            return new ProducerBuilder<int, IList<AppointmentCreateUpdateDto>>(new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                Acks = Acks.All,
                MessageSendMaxRetries = 5,
                RetryBackoffMs = 1000,
                MessageTimeoutMs = 5000
            })
            .SetLogHandler((_, _) => { })
            .SetKeySerializer(new VetKeySerializer())
            .SetValueSerializer(new VetValueSerializer())
            .Build();
        });
        services.AddSingleton<VetKafkaProducer>();
        services.AddHostedService<AppointmentGeneratorWorker>();
        return services;
    }
}
