using System.Text.Json;
using Confluent.Kafka;
using DryCleaning.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DryCleaning.Generator;

internal sealed class OrderProducer(IConfiguration config, ILogger<OrderProducer> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken token)
    {
        var settings = new ProducerConfig
        {
            BootstrapServers = config.GetConnectionString("kafka") ?? throw new InvalidOperationException("Kafka connection required"),
            EnableIdempotence = true,
            MessageTimeoutMs = 10000
        };
        using var producer = new ProducerBuilder<string, string>(settings).Build();
        var generator = new OrderGenerator();
        while (!token.IsCancellationRequested)
        {
            var message = new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = JsonSerializer.Serialize(generator.Next())
            };
            while (true)
            {
                try
                {
                    await producer.ProduceAsync(OrderStream.Topic, message, token);
                    log.LogInformation("Отправлен заказ {Key}", message.Key);
                    break;
                }
                catch (ProduceException<string, string> ex) when (!ex.Error.IsFatal)
                {
                    log.LogWarning(ex, "Повтор отправки через 3 секунды");
                    await Task.Delay(TimeSpan.FromSeconds(3), token);
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(5), token);
        }
    }
}
