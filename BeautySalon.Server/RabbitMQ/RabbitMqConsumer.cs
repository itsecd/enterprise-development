using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BeautySalon.Server.RabbitMq;

/// <summary>
/// Фоновый consumer RabbitMQ, читающий события о записях.
/// </summary>
/// <param name="configuration">Конфигурация брокера.</param>
/// <param name="logger">Логгер.</param>
public class RabbitMqConsumer(IConfiguration configuration, ILogger<RabbitMqConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Фоновое подключение и чтение брокера.
    /// </summary>
    /// <param name="stoppingToken">Токен остановки.</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var connectionString = configuration.GetConnectionString("messaging")
                    ?? throw new InvalidOperationException("Не задана строка подключения 'messaging'.");

                var factory = new ConnectionFactory { Uri = new Uri(connectionString) };

                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare(
                    queue: RabbitMqPublisher.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false);

                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += (_, args) =>
                {
                    var json = Encoding.UTF8.GetString(args.Body.ToArray());
                    logger.LogInformation("RabbitMQ consumer: получено сообщение из очереди {Queue}: {Message}",
                        RabbitMqPublisher.QueueName, json);
                };

                channel.BasicConsume(
                    queue: RabbitMqPublisher.QueueName,
                    autoAck: true,
                    consumer: consumer);

                logger.LogInformation("RabbitMQ consumer запущен и ожидает сообщения.");

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "RabbitMQ consumer: не удалось подключиться к брокеру. Повтор через 3 секунды...");
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}