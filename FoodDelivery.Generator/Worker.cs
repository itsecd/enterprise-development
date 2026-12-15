using FoodDelivery.Contracts.Grpc;
using FoodDelivery.Contracts.Orders;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator;

/// <summary>
/// Фоновый сервис, генерирующий контракты заказов и передающий их на сервер по gRPC в потоковом режиме.
/// </summary>
public sealed class Worker(
    OrderIngestion.OrderIngestionClient grpcClient,
    OrderContractFaker faker,
    IOptions<GeneratorOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);

        var settings = options.Value;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var refData = await grpcClient.GetReferenceDataAsync(new Empty(), cancellationToken: stoppingToken);
                var validRestaurants = refData.Restaurants.Where(r => r.DishIds.Count > 0).ToList();

                if (refData.ClientIds.Count == 0 || validRestaurants.Count == 0)
                {
                    logger.LogWarning("В БД отсутствуют клиенты или рестораны с блюдами. Повтор через {Seconds} с.", settings.BatchPauseSeconds);
                    await Task.Delay(TimeSpan.FromSeconds(settings.BatchPauseSeconds), stoppingToken);
                    continue;
                }

                logger.LogInformation(
                    "Открытие gRPC-потока для отправки {BatchSize} сгенерированных заказов...",
                    settings.BatchSize);

                using var streamingCall = grpcClient.StreamOrders(cancellationToken: stoppingToken);

                for (var i = 1; i <= settings.BatchSize; i++)
                {
                    stoppingToken.ThrowIfCancellationRequested();

                    var contract = faker.Generate(refData.ClientIds, validRestaurants);
                    await streamingCall.RequestStream.WriteAsync(contract.ToGrpcRequest(), stoppingToken);

                    logger.LogInformation(
                        "Отправлен контракт [{Index}/{Total}]: Клиент={ClientId}, Ресторан={RestaurantId}, Блюда=[{Dishes}]",
                        i,
                        settings.BatchSize,
                        contract.ClientId,
                        contract.RestaurantId,
                        string.Join(", ", contract.DishIds));

                    if (settings.SendIntervalMilliseconds > 0)
                    {
                        await Task.Delay(settings.SendIntervalMilliseconds, stoppingToken);
                    }
                }

                await streamingCall.RequestStream.CompleteAsync();
                var response = await streamingCall.ResponseAsync;

                logger.LogInformation(
                    "Ответ сервера: {Message} (Получено: {Received}, Сохранено: {Saved}, Ошибок: {Failed})",
                    response.Message,
                    response.ReceivedCount,
                    response.SavedCount,
                    response.FailedCount);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (RpcException ex)
            {
                logger.LogError(ex, "Ошибка gRPC при потоковой отправке контрактов (StatusCode: {StatusCode}).", ex.StatusCode);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Непредвиденная ошибка в генераторе контрактов.");
            }

            await Task.Delay(TimeSpan.FromSeconds(settings.BatchPauseSeconds), stoppingToken);
        }
    }
}