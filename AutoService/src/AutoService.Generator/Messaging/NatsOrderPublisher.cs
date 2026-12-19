using System.Text.Json;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Messaging;
using AutoService.Generator.Options;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace AutoService.Generator.Messaging;

/// <summary>
/// Отправляет заказы в NATS JetStream
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="options">Настройки генератора</param>
/// <param name="logger">Логгер</param>
public class NatsOrderPublisher(
    INatsConnection connection,
    IOptions<GeneratorOptions> options,
    ILogger<NatsOrderPublisher> logger) : IOrderPublisher
{
    private readonly NatsJSContext _jetStream = new(connection);

    /// <inheritdoc />
    public async Task EnsureStreamAsync(CancellationToken cancellationToken)
    {
        var config = new StreamConfig(OrderMessaging.StreamName, [OrderMessaging.Subject])
        {
            MaxAge = OrderMessaging.StreamMaxAge
        };
        await _jetStream.CreateOrUpdateStreamAsync(config, cancellationToken);
    }

    /// <inheritdoc />
    public async Task PublishAsync(OrderEditDto order, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(order, OrderMessaging.SerializerOptions);
        var settings = options.Value;

        // Один идентификатор на все попытки: JetStream отсеивает повторные публикации
        // с тем же MsgId в пределах окна дедупликации
        var publishOptions = new NatsJSPubOpts { MsgId = Guid.NewGuid().ToString() };

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var ack = await _jetStream.PublishAsync(OrderMessaging.Subject, payload, opts: publishOptions,
                    cancellationToken: cancellationToken);

                // Ответ «дубликат» значит, что брокер уже принял этот заказ в одной из прошлых попыток
                if (ack.Error is null && ack.Duplicate)
                {
                    return;
                }

                ack.EnsureSuccess();
                return;
            }
            catch (Exception exception)
                when ((exception is NatsException or TimeoutException) && attempt < settings.PublishAttempts)
            {
                var delay = TimeSpan.FromSeconds(settings.RetryDelaySeconds * Math.Pow(2, attempt - 1));
                logger.LogWarning(exception,
                    "Не удалось отправить заказ в NATS, попытка {Attempt} из {Attempts}. Повтор через {Delay} с",
                    attempt, settings.PublishAttempts, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}
