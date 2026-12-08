using System.Text.Json;
using BeautySalon.Application.Contracts.Appointments;
using BeautySalon.Generator.Infrastructure;
using BeautySalon.Generator.RabbitMq.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace BeautySalon.Generator.RabbitMq.Infrastructure;

/// <summary>
/// Отправка контрактов записей в очередь RabbitMQ. Подключение к брокеру происходит с ретраями с растущей задержкой.
/// </summary>
/// <param name="serviceProvider">Провайдер служб</param>
/// <param name="options">Параметры RabbitMQ</param>
/// <param name="logger">Логгер</param>
public class BeautySalonRabbitMqProducer(
    IServiceProvider serviceProvider,
    IOptions<RabbitMqProducerOptions> options,
    ILogger<BeautySalonRabbitMqProducer> logger) : IProducerService, IAsyncDisposable
{
    private readonly RabbitMqProducerOptions _options = options.Value;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IChannel? _channel;

    /// <inheritdoc/>
    public async Task SendAsync(IList<AppointmentCreateUpdateDto> batch, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(batch);
        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        await _lock.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetChannelAsync(cancellationToken);
            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _options.QueueName,
                mandatory: true,
                basicProperties: properties,
                body: payload,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _lock.Release();
        }

        logger.LogInformation("Отправлена пачка из {count} записей в очередь {queue}", batch.Count, _options.QueueName);
    }

    /// <summary>
    /// Подключается к RabbitMQ, открывает канал и объявляет очередь с повторными попытками
    /// </summary>
    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
        {
            return _channel;
        }

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var connection = serviceProvider.GetRequiredService<IConnection>();
                var channel = await connection.CreateChannelAsync(
                    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
                    cancellationToken);

                await channel.QueueDeclareAsync(
                    queue: _options.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: cancellationToken);

                logger.LogInformation("Подключение к RabbitMQ установлено, очередь {queue} готова", _options.QueueName);
                _channel = channel;
                return channel;
            }
            catch (Exception ex) when (attempt < _options.ConnectRetryCount && !cancellationToken.IsCancellationRequested)
            {
                var delay = TimeSpan.FromSeconds(Math.Min(_options.ConnectRetryDelaySeconds * Math.Pow(2, attempt - 1), 30));
                logger.LogWarning(ex, "Попытка {attempt}/{max} подключения к RabbitMQ не удалась, повтор через {delay} с",
                    attempt, _options.ConnectRetryCount, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.CloseAsync();
            _channel.Dispose();
        }

        _lock.Dispose();
        GC.SuppressFinalize(this);
    }
}
