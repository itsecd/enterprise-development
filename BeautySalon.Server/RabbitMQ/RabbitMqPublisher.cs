using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace BeautySalon.Server.RabbitMq;

/// <summary>
/// Публикатор в RabbitMQ с повторными попытками подключения к брокеру.
/// </summary>
/// <param name="configuration"></param>
/// <param name="logger"></param>
public class RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger) : IRabbitMqPublisher, IDisposable
{
    /// <summary>Имя очереди для событий о записях.</summary>
    public const string QueueName = "appointments";

    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;
    private IModel? _channel;

    /// <inheritdoc />
    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        var channel = await GetChannelAsync(cancellationToken);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";

        channel.BasicPublish(
            exchange: string.Empty,
            routingKey: QueueName,
            basicProperties: properties,
            body: body);

        logger.LogInformation("RabbitMQ: сообщение опубликовано в очередь {Queue}.", QueueName);
    }

    private async Task<IModel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true }) return _channel;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (_channel is { IsOpen: true }) return _channel;

            var connectionString = configuration.GetConnectionString("messaging")
                ?? throw new InvalidOperationException("Не задана строка подключения 'messaging'.");

            var factory = new ConnectionFactory { Uri = new Uri(connectionString) };

            const int maxAttempts = 10;
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    _connection = factory.CreateConnection();
                    _channel = _connection.CreateModel();
                    _channel.QueueDeclare(queue: QueueName, durable: true, exclusive: false, autoDelete: false);

                    logger.LogInformation("RabbitMQ: подключение к брокеру установлено (попытка {Attempt}).", attempt);
                    return _channel;
                }
                catch (Exception ex) when (attempt < maxAttempts)
                {
                    logger.LogWarning(ex,
                        "RabbitMQ недоступен (попытка {Attempt}/{MaxAttempts}). Повтор через 2 секунды...",
                        attempt, maxAttempts);
                    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                }
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        _lock.Dispose();
    }
}