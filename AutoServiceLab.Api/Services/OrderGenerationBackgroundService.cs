using AutoServiceLab.Application.Contracts.Messages;
using AutoServiceLab.Domain.Entities;
using AutoServiceLab.Domain.Repositories;
using NATS.Client.Core;

namespace AutoServiceLab.Api.Services;

/// <summary>
/// Получает пакеты сгенерированных заказов через NATS и сохраняет их в базе данных
/// </summary>
/// <param name="nats">Подключение к NATS</param>
/// <param name="scopeFactory">Фабрика областей внедрения зависимостей</param>
/// <param name="state">Состояние подписки и запроса генерации</param>
/// <param name="logger">Регистратор событий сервиса</param>
public class OrderGenerationBackgroundService(
    INatsConnection nats,
    IServiceScopeFactory scopeFactory,
    OrderGenerationSubscriptionState state,
    ILogger<OrderGenerationBackgroundService> logger) : BackgroundService
{
    private const string ResponseSubject = "autoservice.orders.generated";

    private readonly INatsConnection _nats = nats;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly OrderGenerationSubscriptionState _state = state;
    private readonly ILogger<OrderGenerationBackgroundService> _logger = logger;

    /// <summary>
    /// Выполняет подписку на получение сгенерированных заказов и сохраняет их в базе данных
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        try
        {
            await ConnectWithRetryAsync(stoppingToken);

            await using var subscription =
                await _nats.SubscribeCoreAsync<GeneratedOrdersBatch>(
                    ResponseSubject,
                    cancellationToken: stoppingToken);

            await _nats.PingAsync(stoppingToken);

            _state.SetSubscriptionReady();

            _logger.LogInformation(
                "Подписка API на {Subject} готова.",
                ResponseSubject);

            await foreach (var message in subscription.Msgs.ReadAllAsync(
                stoppingToken))
            {
                if (message.Data is null)
                    continue;

                var batch = message.Data;

                if (!_state.IsCurrentRequest(batch.RequestId))
                {
                    _logger.LogDebug(
                        "Пропущен пакет другого запроса: {RequestId}.",
                        batch.RequestId);

                    continue;
                }

                try
                {
                    await SaveBatchAsync(batch, stoppingToken);

                    if (batch.IsFinal)
                    {
                        _state.CompleteRequest();

                        _logger.LogInformation(
                            "Получен последний пакет. RequestId: {RequestId}.",
                            batch.RequestId);
                    }
                }
                catch (Exception ex)
                {
                    _state.FailRequest(ex);

                    _logger.LogError(
                        ex,
                        "Ошибка сохранения пакета. RequestId: {RequestId}.",
                        batch.RequestId);

                    break;
                }
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Сервис получения заказов завершился с ошибкой.");

            _state.FailRequest(ex);
        }
    }

    private async Task ConnectWithRetryAsync(
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _nats.ConnectAsync();
                await _nats.PingAsync(cancellationToken);

                _logger.LogInformation("API подключилось к NATS.");

                return;
            }
            catch (Exception ex)
                when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(
                    ex,
                    "Не удалось подключиться к NATS. Повтор через 5 секунд.");

                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellationToken);
            }
        }
    }

    private async Task SaveBatchAsync(
        GeneratedOrdersBatch batch,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var clientRepository =
            scope.ServiceProvider.GetRequiredService<IClientRepository>();

        var carRepository =
            scope.ServiceProvider.GetRequiredService<ICarRepository>();

        var orderRepository =
            scope.ServiceProvider.GetRequiredService<IServiceOrderRepository>();

        foreach (var dto in batch.Orders)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var client = await clientRepository.GetAsync(dto.ClientId);
            var car = await carRepository.GetAsync(dto.CarId);

            if (client is null || car is null)
            {
                _logger.LogWarning(
                    "Заказ пропущен: клиент {ClientId} или автомобиль {CarId} не найден.",
                    dto.ClientId,
                    dto.CarId);

                continue;
            }

            var order = new ServiceOrder
            {
                ClientId = dto.ClientId,
                CarId = dto.CarId,
                Client = client,
                Car = car,
                IssueDate = dto.IssueDate
            };

            await orderRepository.AddAsync(order);
        }

        _logger.LogInformation(
            "Сохранён пакет. RequestId: {RequestId}, количество: {Count}, последний: {IsFinal}.",
            batch.RequestId,
            batch.Orders.Count,
            batch.IsFinal);
    }
}