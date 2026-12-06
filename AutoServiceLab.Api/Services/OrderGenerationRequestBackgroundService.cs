using AutoServiceLab.Api.Options;
using AutoServiceLab.Application.Contracts.Messages;
using AutoServiceLab.Domain.Repositories;
using Microsoft.Extensions.Options;
using NATS.Client.Core;

namespace AutoServiceLab.Api.Services;

/// <summary>
/// Отправляет запрос на генерацию заказов и ожидает завершения их сохранения
/// </summary>
/// <param name="nats">Подключение к NATS</param>
/// <param name="scopeFactory">Фабрика областей внедрения зависимостей</param>
/// <param name="options">Настройки генерации заказов</param>
/// <param name="state">Состояние подписки и запроса генерации</param>
/// <param name="logger">Регистратор событий сервиса</param>
public class OrderGenerationRequestBackgroundService(
    INatsConnection nats,
    IServiceScopeFactory scopeFactory,
    IOptions<OrderGenerationOptions> options,
    OrderGenerationSubscriptionState state,
    ILogger<OrderGenerationRequestBackgroundService> logger) : BackgroundService
{
    private const string ReadySubject = "autoservice.generator.ready";

    private static readonly TimeSpan _generatorReadyTimeout =
        TimeSpan.FromSeconds(30);

    private static readonly TimeSpan _responseTimeout =
        TimeSpan.FromMinutes(2);

    private readonly INatsConnection _nats = nats;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly OrderGenerationOptions _options = options.Value;
    private readonly OrderGenerationSubscriptionState _state = state;
    private readonly ILogger<OrderGenerationRequestBackgroundService> _logger = logger;

    /// <summary>
    /// Ожидает готовности генератора, отправляет запрос и ожидает завершения генерации
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        try
        {
            await _state.WaitUntilSubscriptionReadyAsync(stoppingToken);

            await using var subscription =
                await _nats.SubscribeCoreAsync<string>(
                    ReadySubject,
                    cancellationToken: stoppingToken);

            await _nats.PingAsync(stoppingToken);

            _logger.LogInformation(
                "Ожидание готовности генератора...");

            using (var readyCts =
                CancellationTokenSource.CreateLinkedTokenSource(stoppingToken))
            {
                readyCts.CancelAfter(_generatorReadyTimeout);

                var generatorReady = false;

                try
                {
                    await foreach (var message in subscription.Msgs.ReadAllAsync(
                        readyCts.Token))
                    {
                        if (message.Data != "ready")
                            continue;

                        generatorReady = true;
                        break;
                    }
                }
                catch (OperationCanceledException)
                    when (!stoppingToken.IsCancellationRequested)
                {
                    throw new TimeoutException(
                        $"Генератор не сообщил о готовности за {_generatorReadyTimeout.TotalSeconds} секунд.");
                }

                if (!generatorReady)
                {
                    throw new InvalidOperationException(
                        "Поток сигналов готовности генератора завершился.");
                }
            }

            _logger.LogInformation("Генератор готов.");

            using var scope = _scopeFactory.CreateScope();

            var clientRepository =
                scope.ServiceProvider.GetRequiredService<IClientRepository>();

            var carRepository =
                scope.ServiceProvider.GetRequiredService<ICarRepository>();

            var clients = await clientRepository.GetAllAsync();
            var cars = await carRepository.GetAllAsync();

            if (clients.Count == 0 || cars.Count == 0)
            {
                _logger.LogWarning(
                    "Генерация не запущена: отсутствуют клиенты или автомобили.");

                return;
            }

            var request = new GenerateOrdersRequest
            {
                ClientIds = [.. clients.Select(c => c.Id)],
                CarIds = [.. cars.Select(c => c.Id)],
                Count = _options.Count
            };

            _state.SetRequestId(request.RequestId);

            await _nats.PublishAsync(
                _options.RequestSubject,
                request,
                cancellationToken: stoppingToken);

            _logger.LogInformation(
                "Запрос отправлен. RequestId: {RequestId}, количество: {Count}.",
                request.RequestId,
                request.Count);

            using var responseCts =
                CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);

            responseCts.CancelAfter(_responseTimeout);

            try
            {
                await _state.WaitUntilRequestCompletedAsync(responseCts.Token);

                _logger.LogInformation(
                    "Генерация и сохранение заказов завершены. RequestId: {RequestId}.",
                    request.RequestId);
            }
            catch (OperationCanceledException)
                when (!stoppingToken.IsCancellationRequested)
            {
                throw new TimeoutException(
                    "Не получен последний пакет за 2 минуты.");
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Процесс генерации заказов завершился с ошибкой.");
        }
    }
}
