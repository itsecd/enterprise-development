using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CarWash.Infrastructure.Kafka;

/// <summary>
/// Подключение фоновой обработки заказов к серверу автомойки.
/// </summary>
public static class KafkaExtensions
{
    /// <summary>
    /// Регистрирует клиент Kafka с ручным подтверждением сообщений после обработки.
    /// </summary>
    public static void AddOrderConsumer(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaConsumer<Ignore, string>("kafka", configureSettings: settings =>
        {
            settings.Config.GroupId = "carwash-api";
            settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
            settings.Config.EnableAutoCommit = false;
            settings.Config.AllowAutoCreateTopics = true;
            settings.Config.ReconnectBackoffMs = 500;
            settings.Config.ReconnectBackoffMaxMs = 10000;
        });
        builder.AddKafkaProducer<Null, string>("kafka", configureSettings: settings =>
        {
            // Ограничиваем общее время доставки в DLT, включая повторы самого клиента.
            settings.Config.MessageTimeoutMs = 10000;
        });
        builder.Services.AddHostedService<OrderConsumer>();
    }
}
