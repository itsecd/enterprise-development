using AutoServiceLab.Application.Contracts.Messages;
using AutoServiceLab.Generator.Nats.Host.Options;
using Microsoft.Extensions.Options;
using NATS.Client.Core;

namespace AutoServiceLab.Generator.Nats.Host.Services;

/// <summary>
/// Принимает запросы на генерацию заказов через NATS
/// и публикует сгенерированные пакеты.
/// </summary>
public class NatsOrderGeneratorWorker(
    INatsConnection nats,
    IOptions<NatsGeneratorOptions> options,
    ILogger<NatsOrderGeneratorWorker> logger) : BackgroundService
{
    private readonly INatsConnection _nats = nats;
    private readonly NatsGeneratorOptions _options = options.Value;
    private readonly ILogger<NatsOrderGeneratorWorker> _logger = logger;

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        ValidateOptions();

        await ConnectWithRetryAsync(stoppingToken);

        await using var subscription =
            await _nats.SubscribeCoreAsync<GenerateOrdersRequest>(
                _options.RequestSubject,
                cancellationToken: stoppingToken);

        await _nats.PingAsync(stoppingToken);

        _logger.LogInformation(
            "Генератор подписан на {Subject}.",
            _options.RequestSubject);

        using var readyCts =
            CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);

        var readyTask = PublishReadySignalsAsync(readyCts.Token);

        try
        {
            await foreach (var message in subscription.Msgs.ReadAllAsync(
                stoppingToken))
            {
                if (message.Data is null)
                    continue;

                try
                {
                    await ProcessRequestAsync(
                        message.Data,
                        stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Ошибка генерации заказов. RequestId: {RequestId}.",
                        message.Data.RequestId);
                }
            }
        }
        finally
        {
            await readyCts.CancelAsync();

            try
            {
                await readyTask;
            }
            catch (OperationCanceledException)
                when (readyCts.IsCancellationRequested)
            {
            }
        }
    }

    private void ValidateOptions()
    {
        if (_options.BatchSize <= 0)
            throw new InvalidOperationException(
                "Generator:BatchSize должен быть больше нуля.");

        if (_options.PayloadLimit < 0)
            throw new InvalidOperationException(
                "Generator:PayloadLimit не может быть отрицательным.");

        if (_options.WaitTime < 0)
            throw new InvalidOperationException(
                "Generator:WaitTime не может быть отрицательным.");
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

                _logger.LogInformation(
                    "Подключение к NATS установлено.");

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

    private async Task PublishReadySignalsAsync(
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _nats.PublishAsync(
                    _options.ReadySubject,
                    "ready",
                    cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Не удалось отправить сигнал готовности генератора.");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(2),
                cancellationToken);
        }
    }

    private async Task ProcessRequestAsync(
        GenerateOrdersRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Count < 0)
        {
            _logger.LogWarning(
                "Получен запрос с некорректным количеством записей: {Count}.",
                request.Count);

            await PublishBatchAsync(
                request.RequestId,
                [],
                true,
                cancellationToken);

            return;
        }

        var totalCount = Math.Min(
            request.Count,
            _options.PayloadLimit);

        _logger.LogInformation(
            "Начата генерация заказов. Запрос: {RequestId}, количество: {Count}.",
            request.RequestId,
            totalCount);

        var orders = ServiceOrderGenerator.Generate(
            request.ClientIds,
            request.CarIds,
            totalCount);

        var batches = orders
            .Chunk(_options.BatchSize)
            .ToArray();

        if (batches.Length == 0)
        {
            await PublishBatchAsync(
                request.RequestId,
                [],
                true,
                cancellationToken);

            return;
        }

        for (var i = 0; i < batches.Length; i++)
        {
            var isFinal = i == batches.Length - 1;

            await PublishBatchAsync(
                request.RequestId,
                [.. batches[i]],
                isFinal,
                cancellationToken);

            if (!isFinal && _options.WaitTime > 0)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(_options.WaitTime),
                    cancellationToken);
            }
        }

        _logger.LogInformation(
            "Генерация завершена. Запрос: {RequestId}, пакетов: {BatchCount}.",
            request.RequestId,
            batches.Length);
    }

    private async Task PublishBatchAsync(
        Guid requestId,
        List<AutoServiceLab.Application.Contracts.Dtos.ServiceOrders.ServiceOrderCreateUpdateDto> orders,
        bool isFinal,
        CancellationToken cancellationToken)
    {
        var batch = new GeneratedOrdersBatch
        {
            RequestId = requestId,
            Orders = orders,
            IsFinal = isFinal
        };

        await _nats.PublishAsync(
            _options.ResponseSubject,
            batch,
            cancellationToken: cancellationToken);
    }
}
