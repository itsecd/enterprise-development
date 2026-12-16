using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Contracts.Protos;
using FoodDelivery.Domain.Enums;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace FoodDelivery.Api.Grpc;

/// <summary>
/// Фоновая служба получения сгенерированных заказов по потоковому gRPC-соединению
/// </summary>
public class OrderGeneratorGrpcClient(
    OrderGeneratorService.OrderGeneratorServiceClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderGeneratorGrpcClient> logger) : BackgroundService
{
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Чтение потока сгенерированных пачек заказов и их пакетное сохранение в базу данных
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogInformation("Подключение к gRPC-серверу генерации заказов");

                using var call = client.GetOrderStream(new Empty(), cancellationToken: stoppingToken);
                await foreach (var batch in call.ResponseStream.ReadAllAsync(stoppingToken))
                {
                    List<OrderCreateUpdateDto> contracts = [.. batch.Orders.Select(MapOrder)];

                    await using var scope = scopeFactory.CreateAsyncScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    await orderService.CreateBatch(contracts);

                    logger.LogInformation("Получено и сохранено заказов из gRPC-потока: {Count}", contracts.Count);

                    if (batch.IsFinal)
                    {
                        logger.LogInformation("Приём сгенерированных заказов по gRPC-потоку завершён");
                        return;
                    }
                }

                logger.LogWarning("gRPC-поток закрылся до получения финальной пачки, повторное подключение через {Delay} с", _retryDelay.TotalSeconds);
                await Task.Delay(_retryDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (RpcException ex)
            {
                logger.LogWarning(ex, "Ошибка связи с gRPC-генератором ({StatusCode}), повтор через {Delay} с", ex.StatusCode, _retryDelay.TotalSeconds);
                await Task.Delay(_retryDelay, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при сохранении сгенерированных заказов, повтор через {Delay} с", _retryDelay.TotalSeconds);
                await Task.Delay(_retryDelay, stoppingToken);
            }
        }
    }

    private static OrderCreateUpdateDto MapOrder(OrderContractMessage message)
    {
        var status = System.Enum.IsDefined((OrderStatus)message.Status)
            ? (OrderStatus)message.Status
            : OrderStatus.Created;

        var paymentMethod = System.Enum.IsDefined((PaymentMethod)message.PaymentMethod)
            ? (PaymentMethod)message.PaymentMethod
            : PaymentMethod.Card;

        return new OrderCreateUpdateDto
        {
            CustomerId = message.CustomerId,
            RestaurantId = message.RestaurantId,
            CourierId = message.CourierId,
            CreatedAt = message.CreatedAt?.ToDateTime() ?? DateTime.UtcNow,
            DeliveredAt = message.DeliveredAt?.ToDateTime(),
            DeliveryAddress = message.DeliveryAddress,
            Status = status,
            PaymentMethod = paymentMethod,
            DeliveryFee = Convert.ToDecimal(message.DeliveryFee),
            Items = [.. message.Items.Select(item => new OrderContractItemDto
            {
                DishId = item.DishId,
                Quantity = item.Quantity,
                UnitPrice = Convert.ToDecimal(item.UnitPrice)
            })]
        };
    }
}
