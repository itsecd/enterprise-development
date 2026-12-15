using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace AutoService.Messaging;

/// <summary>Подключает сервер к очереди сгенерированных заказов.</summary>
public static class MessagingRegistration
{
    /// <summary>Регистрирует обработчик RabbitMQ и проверку его готовности.</summary>
    public static void AddAutoServiceMessaging(this IHostApplicationBuilder builder)
    {
        var connection = builder.Configuration.GetConnectionString("rabbitmq")
            ?? throw new InvalidOperationException("ConnectionStrings:rabbitmq is required.");

        builder.Services.AddSingleton(new ConnectionFactory
        {
            Uri = new Uri(connection),
            AutomaticRecoveryEnabled = false,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(5)
        });
        builder.Services.AddSingleton<OrderDeliveryHandler>();
        builder.Services.AddSingleton<OrderConsumer>();
        builder.Services.AddHostedService(services => services.GetRequiredService<OrderConsumer>());
        builder.Services.AddHealthChecks().AddCheck<OrderConsumerHealthCheck>("rabbitmq-order-consumer");
    }
}
