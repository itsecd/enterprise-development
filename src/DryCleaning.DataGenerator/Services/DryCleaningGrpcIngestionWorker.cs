using DryCleaning.Contracts.Grpc;
using DryCleaning.DataGenerator.Options;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace DryCleaning.DataGenerator.Services;

/// <summary>Фоновый сервис потоковой передачи сгенерированных контрактов на сервер через gRPC</summary>
/// <param name="grpcClient">Типизированный gRPC-клиент</param>
/// <param name="generator">Генератор контрактов на основе Bogus</param>
/// <param name="options">Настройки генерации</param>
/// <param name="logger">Логгер</param>
public sealed class DryCleaningGrpcIngestionWorker(
    DryCleaningIngestion.DryCleaningIngestionClient grpcClient,
    DryCleaningContractGenerator generator,
    IOptions<GeneratorOptions> options,
    ILogger<DryCleaningGrpcIngestionWorker> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        if (settings.CategoriesCount <= 0
            || settings.CustomersCount <= 0
            || settings.ItemsCount <= 0
            || settings.OrdersCount <= 0
            || settings.MaxRetryAttempts <= 0
            || settings.RetryDelaySeconds < 0)
        {
            throw new InvalidOperationException("Некорректные параметры конфигурации генератора");
        }

        try
        {
            for (var attempt = 1; attempt <= settings.MaxRetryAttempts; attempt++)
            {
                try
                {
                    logger.LogInformation(
                        "Попытка {Attempt}/{MaxAttempts}: запуск потоковой передачи контрактов по gRPC",
                        attempt,
                        settings.MaxRetryAttempts);

                    using var call = grpcClient.StreamContracts(cancellationToken: stoppingToken);

                    foreach (var message in generator.GenerateBatch(settings))
                    {
                        await call.RequestStream.WriteAsync(message, stoppingToken);
                    }

                    await call.RequestStream.CompleteAsync();

                    var summary = await call.ResponseAsync;

                    logger.LogInformation(
                        "Потоковая передача gRPC завершена: добавлено {Categories} категорий, {Customers} клиентов, {Items} изделий и {Orders} заказов",
                        summary.CategoriesAdded,
                        summary.CustomersAdded,
                        summary.ItemsAdded,
                        summary.OrdersAdded);

                    return;
                }
                catch (RpcException ex) when (!stoppingToken.IsCancellationRequested && attempt < settings.MaxRetryAttempts)
                {
                    logger.LogWarning(
                        ex,
                        "gRPC-сервер недоступен ({StatusCode}), повторная попытка через {Delay} сек",
                        ex.StatusCode,
                        settings.RetryDelaySeconds);

                    await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelaySeconds), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogWarning("Потоковая передача контрактов остановлена по запросу отмены");
        }
    }
}