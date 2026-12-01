using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace MuseumSystem.Infrastructure.RabbitMq;

/// <summary>
/// Поставщик соединения с RabbitMQ.
/// Соединение создается 1 раз и переиспользуется если брокер недоступен
/// подключение повторяется заданное число раз с паузой
/// </summary>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="logger">Логгер</param>
public sealed class RabbitMqConnectionProvider(
    IConfiguration configuration,
    ILogger<RabbitMqConnectionProvider> logger) : IAsyncDisposable
{
    private readonly SemaphoreSlim _sync = new(1, 1);
    private readonly string _connectionString = configuration.GetConnectionString("rabbitmq")
        ?? throw new InvalidOperationException("Строка подключения 'rabbitmq' не найдена в конфигурации");
    private readonly int _retryAttempts = configuration.GetValue("RabbitMQ:RetryAttempts", 10);
    private readonly int _retryDelaySeconds = configuration.GetValue("RabbitMQ:RetryDelaySeconds", 3);
    private IConnection? _connection;

    /// <summary>
    /// Возвращает открытое соединение, при необходимости подключается к брокеру с повторами
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Открытое соединение</returns>
    public async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true })
            return _connection;

        await _sync.WaitAsync(cancellationToken);
        try
        {
            // Проверка повторяется под блокировкой, чтобы не создавать два соединения
            if (_connection is { IsOpen: true })
                return _connection;

            var factory = new ConnectionFactory { Uri = new Uri(_connectionString) };

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    _connection = await factory.CreateConnectionAsync(cancellationToken);
                    logger.LogInformation("Соединение с RabbitMQ установлено");
                    return _connection;
                }
                catch (Exception ex) when (attempt < _retryAttempts)
                {
                    logger.LogWarning(
                        ex,
                        "Не удалось подключиться к RabbitMQ, попытка {Attempt} из {Attempts}, повтор через {Delay} с",
                        attempt, _retryAttempts, _retryDelaySeconds);

                    await Task.Delay(TimeSpan.FromSeconds(_retryDelaySeconds), cancellationToken);
                }
            }
        }
        finally
        {
            _sync.Release();
        }
    }

    /// <summary>
    /// Закрывает соединение с брокером
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _sync.Dispose();
    }
}