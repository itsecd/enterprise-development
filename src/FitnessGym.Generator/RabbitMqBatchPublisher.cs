using System.Text.Json;
using FitnessGym.Contracts.Generation;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace FitnessGym.Generator;

/// <summary>
/// Отправляет устойчивые сообщения с подтверждением брокера и повтором того же MessageId при сбое.
/// </summary>
public sealed class RabbitMqBatchPublisher : IAsyncDisposable
{
    private readonly ConnectionFactory _factory;
    private readonly string _queueName;
    private readonly ILogger<RabbitMqBatchPublisher> _logger;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqBatchPublisher(string connectionString, string queueName, ILogger<RabbitMqBatchPublisher> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queueName);
        _queueName = queueName;
        _logger = logger;
        _factory = new ConnectionFactory
        {
            Uri = new Uri(connectionString),
            ClientProvidedName = "fitnessgym-generator",
            AutomaticRecoveryEnabled = false,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
            RequestedHeartbeat = TimeSpan.FromSeconds(10),
        };
    }

    public async Task PublishAsync(GeneratedDataBatch batch, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(batch, GenerationProtocol.JsonOptions);
        if (body.Length > GenerationProtocol.MaxMessageBytes)
        {
            throw new InvalidOperationException("Размер пакета превышает 1 МиБ.");
        }
        var retrySeconds = 1;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (_channel is null)
                {
                    _connection = await _factory.CreateConnectionAsync(cancellationToken);
                    _channel = await _connection.CreateChannelAsync(
                        new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
                        cancellationToken);
                    await _channel.QueueDeclareAsync(_queueName + ".rejected", durable: true, exclusive: false,
                        autoDelete: false, cancellationToken: cancellationToken);
                    await _channel.QueueDeclareAsync(_queueName, durable: true, exclusive: false,
                        autoDelete: false, arguments: new Dictionary<string, object?>
                        {
                            ["x-dead-letter-exchange"] = "",
                            ["x-dead-letter-routing-key"] = _queueName + ".rejected",
                        }, cancellationToken: cancellationToken);
                }
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(15));
                await _channel.BasicPublishAsync(exchange: "", routingKey: _queueName, mandatory: true,
                    basicProperties: new BasicProperties
                    {
                        Persistent = true,
                        ContentType = "application/json",
                        MessageId = batch.MessageId.ToString(),
                        Type = nameof(GeneratedDataBatch),
                    }, body: body, cancellationToken: timeout.Token);
                _logger.LogInformation("Брокер подтвердил пакет {MessageId}: клиентов {Count}.", batch.MessageId, batch.Clients.Count);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogWarning("Отправка пакета {MessageId} не подтверждена ({ErrorType}). Повтор через {Seconds} с.",
                    batch.MessageId, exception.GetType().Name, retrySeconds);
                await DisposeAsync();
                await Task.Delay(TimeSpan.FromSeconds(retrySeconds), cancellationToken);
                retrySeconds = Math.Min(retrySeconds * 2, 30);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.DisposeAsync();
            _channel = null;
        }
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }
}
