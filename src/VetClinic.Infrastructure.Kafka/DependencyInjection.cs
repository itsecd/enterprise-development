using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace VetClinic.Infrastructure.Kafka;

public static class DependencyInjection
{
    /// <summary>
    /// Подключить консьюмер Kafka к API. Адрес брокера приходит из Aspire.
    /// </summary>
    public static IHostApplicationBuilder AddKafkaConsumer(
        this IHostApplicationBuilder builder,
        string connectionName)
    {
        var connectionString = builder.Configuration.GetConnectionString(connectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Не задана строка подключения «{connectionName}» для Kafka. "
                + "Запустите приложение через Aspire или укажите ConnectionStrings в конфигурации.");
        }

        builder.Services.AddSingleton(new ConsumerConfig
        {
            BootstrapServers = connectionString,
            GroupId = "vetclinic-api",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            AllowAutoCreateTopics = true,
            BrokerAddressFamily = BrokerAddressFamily.V4
        });

        builder.Services.AddHostedService<AppointmentConsumer>();
        return builder;
    }
}
