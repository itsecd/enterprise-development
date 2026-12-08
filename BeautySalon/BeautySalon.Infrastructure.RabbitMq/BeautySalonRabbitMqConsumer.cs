using System.Text.Json;
using BeautySalon.Application.Contracts.Appointments;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BeautySalon.Infrastructure.RabbitMq;

/// <summary>
/// Фоновая служба, читающая пачки записей из очереди и передающая их в службу записей для сохранения в БД, подключения выполняются с ретраями с растущей задержкой
/// </summary>
/// <param name="serviceProvider">Провайдер служб</param>
/// <param name="options">Параметры RabbitMQ</param>
/// <param name="scopeFactory">Фабрика скоупов</param>
/// <param name="logger">Логгер</param>
public class BeautySalonRabbitMqConsumer(
    IServiceProvider serviceProvider,
    IOptions<RabbitMqConsumerOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<BeautySalonRabbitMqConsumer> logger) : BackgroundService
{
    private readonly RabbitMqConsumerOptions _options = options.Value;

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await CreateChannelWithRetryAsync(stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, args) => HandleMessageAsync(channel, args, stoppingToken);

        await channel.BasicConsumeAsync(_options.QueueName, autoAck: false, consumer, stoppingToken);
        logger.LogInformation("Начато чтение записей из очереди {queue}", _options.QueueName);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Чтение из RabbitMQ остановлено из-за завершения приложения");
        }
    }

    /// <summary>
    /// Обрабатывает одно сообщение
    /// </summary>
    private async Task HandleMessageAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken stoppingToken)
    {
        IList<AppointmentCreateUpdateDto>? batch;
        try
        {
            batch = JsonSerializer.Deserialize<IList<AppointmentCreateUpdateDto>>(args.Body.Span);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Не удалось разобрать сообщение из {queue}, оно будет отброшено", _options.QueueName);
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: false, stoppingToken);
            return;
        }

        if (batch is null || batch.Count == 0)
        {
            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, stoppingToken);
            return;
        }

        try
        {
            using var scope = scopeFactory.CreateScope();
            var appointmentService = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
            var saved = await appointmentService.ReceiveAppointments(batch, stoppingToken);

            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, stoppingToken);
            logger.LogInformation("Получена пачка из {count} записей, сохранено {saved}, пропущено {skipped}",
                batch.Count, saved, batch.Count - saved);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Ошибка при сохранении пачки из {queue}, сообщение будет доставлено повторно", _options.QueueName);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: true, stoppingToken);
        }
    }

    /// <summary>
    /// Подключается к RabbitMQ, открывает канал и объявляет очередь с повторными попытками
    /// </summary>
    private async Task<IChannel> CreateChannelWithRetryAsync(CancellationToken stoppingToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var connection = serviceProvider.GetRequiredService<IConnection>();
                var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await channel.QueueDeclareAsync(
                    queue: _options.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);

                await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: _options.PrefetchCount, global: false, stoppingToken);

                logger.LogInformation("Подключение к RabbitMQ установлено, очередь {queue} готова", _options.QueueName);
                return channel;
            }
            catch (Exception ex) when (attempt < _options.ConnectRetryCount && !stoppingToken.IsCancellationRequested)
            {
                var delay = TimeSpan.FromSeconds(Math.Min(_options.ConnectRetryDelaySeconds * Math.Pow(2, attempt - 1), 30));
                logger.LogWarning(ex, "Попытка {attempt}/{max} подключения к RabbitMQ не удалась, повтор через {delay} с",
                    attempt, _options.ConnectRetryCount, delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
            }
        }
    }
}
