using System.Text.Json;
using AutoService.Contracts;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace AutoService.Generator;

internal sealed class OrderPublisher(ConnectionFactory factory, ILogger logger)
{
    public async Task PublishAsync(IReadOnlyList<GeneratedOrderMessage> messages, CancellationToken cancellationToken)
    {
        const int maxAttempts = 6;
        var next = 0;
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync("autoservice-order-generator", cancellationToken);
                var options = new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true);
                await using var channel = await connection.CreateChannelAsync(options, cancellationToken);
                for (; next < messages.Count; next++)
                {
                    var message = messages[next];
                    var properties = new BasicProperties
                    {
                        MessageId = message.MessageId.ToString("D"),
                        ContentType = "application/json",
                        Persistent = true
                    };
                    var body = JsonSerializer.SerializeToUtf8Bytes(message, JsonSerializerOptions.Web);
                    await channel.BasicPublishAsync("", OrderQueueNames.Incoming, mandatory: true, properties, body, cancellationToken);
                }

                return;
            }
            catch (Exception error) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested &&
                error is BrokerUnreachableException or AlreadyClosedException or PublishException or IOException or TimeoutException)
            {
                var delay = TimeSpan.FromSeconds(Math.Min(8, 1 << (attempt - 1)));
                logger.LogWarning("RabbitMQ не подтвердил отправку. Повтор через {Delay} с. Подтверждено {Sent}/{Total}.",
                    delay.TotalSeconds, next, messages.Count);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}
