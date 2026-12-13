using System.Text.Json;
using System.Text.Json.Serialization;
using Museum.Contracts;
using RabbitMQ.Client;

namespace Museum.Generator;

/// <summary>
/// Генерирует данные музея и отправляет их в очередь RabbitMQ.
/// </summary>
public class Worker(
    ILogger<Worker> logger,
    IConfiguration configuration,
    MuseumDataGenerator generator) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan GenerationInterval = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionString = configuration.GetConnectionString(MuseumMessaging.ConnectionName)
            ?? throw new InvalidOperationException("RabbitMQ connection string is missing.");

        var factory = new ConnectionFactory
        {
            Uri = new Uri(connectionString),
            AutomaticRecoveryEnabled = false
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(
                    cancellationToken: stoppingToken);

                var options = new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true);

                await using var channel = await connection.CreateChannelAsync(
                    options, stoppingToken);

                await channel.QueueDeclareAsync(
                    queue: MuseumMessaging.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);

                logger.LogInformation("Connected to RabbitMQ.");

                while (connection.IsOpen && channel.IsOpen && !stoppingToken.IsCancellationRequested)
                {
                    var data = generator.Generate();
                    var body = JsonSerializer.SerializeToUtf8Bytes(data, JsonOptions);
                    var properties = new BasicProperties
                    {
                        ContentType = "application/json",
                        Persistent = true,
                        MessageId = Guid.NewGuid().ToString()
                    };

                    using var publishTimeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                    publishTimeout.CancelAfter(TimeSpan.FromSeconds(15));

                    await channel.BasicPublishAsync(
                        exchange: string.Empty,
                        routingKey: MuseumMessaging.QueueName,
                        mandatory: true,
                        basicProperties: properties,
                        body: body,
                        cancellationToken: publishTimeout.Token);

                    logger.LogInformation("Published museum data. Message ID: {MessageId}.",
                        properties.MessageId);

                    await Task.Delay(GenerationInterval, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "RabbitMQ connection or publish failed.");
            }

            if (!stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Retrying RabbitMQ connection in {Seconds} seconds.", RetryDelay.TotalSeconds);
                try
                {
                    await Task.Delay(RetryDelay, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }
}
