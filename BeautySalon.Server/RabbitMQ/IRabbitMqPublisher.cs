namespace BeautySalon.Server.RabbitMq;

/// <summary>
/// Публикатор сообщений в RabbitMQ.
/// </summary>
public interface IRabbitMqPublisher
{
    /// <summary>
    /// Публикует сообщение в очередь записей.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="cancellationToken"></param>
    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default);
}