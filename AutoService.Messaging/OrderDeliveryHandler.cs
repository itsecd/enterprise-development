using System.Text.Json;
using AutoService.Application;
using AutoService.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AutoService.Messaging;

internal sealed class OrderDeliveryHandler(IServiceScopeFactory scopes, ILogger<OrderDeliveryHandler> logger)
{
    public async Task HandleAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        GeneratedOrderMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<GeneratedOrderMessage>(delivery.Body.Span, JsonSerializerOptions.Web);
        }
        catch (JsonException)
        {
            message = null;
        }

        if (message is null)
        {
            logger.LogWarning("Rejected a message that does not match the generated order contract.");
        }
        else if (await TryImportAsync(message, cancellationToken))
        {
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);

            return;
        }

        await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false, cancellationToken);
    }

    private async Task<bool> TryImportAsync(GeneratedOrderMessage message, CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var orders = scope.ServiceProvider.GetRequiredService<IOrderService>();
                var stored = await orders.ImportAsync(message, cancellationToken);
                logger.LogInformation("Order message {MessageId} processed. Inserted: {Inserted}.", message.MessageId, stored);

                return true;
            }
            catch (Exception error) when (error is InputValidationException or ResourceConflictException)
            {
                logger.LogWarning("Rejected order message {MessageId} with {ErrorType}.",
                    message.MessageId, error.GetType().Name);

                return false;
            }
            catch (Exception error) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(error, "Import of order message {MessageId} failed on attempt {Attempt}/{Limit}.",
                    message.MessageId, attempt, maxAttempts);
                if (attempt < maxAttempts)
                {
                    await Task.Delay(TimeSpan.FromSeconds(attempt), cancellationToken);
                }
            }
        }

        return false;
    }
}
