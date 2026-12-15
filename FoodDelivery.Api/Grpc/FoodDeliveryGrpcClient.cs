using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace FoodDelivery.Api.Grpc;

/// <summary>
/// Фоновый gRPC-клиент, получающий пакеты заказов из серверного стрима генератора
/// и передающий их в прикладной сервис заказов.
/// </summary>
/// <param name="client">Типизированный gRPC-клиент генератора заказов.</param>
/// <param name="scopeFactory">Фабрика DI-скоупов для вызова scoped-сервисов.</param>
/// <param name="logger">Логгер фонового клиента.</param>
public class FoodDeliveryGrpcClient(
    OrderGrpcService.OrderGrpcServiceClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<FoodDeliveryGrpcClient> logger) : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogInformation("Подключение к gRPC-стриму генератора заказов...");

                using var call = client.GetOrdersStream(new Empty(), cancellationToken: stoppingToken);

                await foreach (var response in call.ResponseStream.ReadAllAsync(stoppingToken))
                {
                    var batch = response.Orders.Select(MapToDto).ToList();

                    await using var scope = scopeFactory.CreateAsyncScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    await orderService.ReceiveOrdersAsync(batch, stoppingToken);

                    if (response.IsFinal)
                    {
                        logger.LogInformation("Получен финальный батч (IsFinal=true). Чтение gRPC-стрима завершено.");
                        return;
                    }
                }

                logger.LogInformation("Сервер закрыл gRPC-стрим заказов.");
                return;
            }
            catch (RpcException ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(
                    ex,
                    "Ошибка gRPC при чтении стрима ({StatusCode}). Повторная попытка через {Delay}с.",
                    ex.StatusCode,
                    RetryDelay.TotalSeconds);

                await Task.Delay(RetryDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Фоновый gRPC-клиент остановлен.");
                return;
            }
        }
    }

    private static OrderCreateUpdateDto MapToDto(OrderCreateUpdateMessage message)
    {
        return new OrderCreateUpdateDto
        {
            CookedAt = message.CookedAt is not null ? message.CookedAt.ToDateTime() : default,
            DeliveredAt = message.DeliveredAt?.ToDateTime(),
            ClientId = message.ClientId,
            RestaurantId = message.RestaurantId,
            Items = message.Items
                .Select(item => new OrderItemCreateUpdateDto
                {
                    DishId = item.DishId,
                    Quantity = item.Quantity
                })
                .ToList()
        };
    }
}
