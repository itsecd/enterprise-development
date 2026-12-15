using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Protos;
using FoodDelivery.Generator.Domain;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace FoodDelivery.Generator.Grpc.Presentation;

/// <summary>
/// gRPC-сервер потоковой генерации заказов (Server Streaming).
/// </summary>
/// <param name="orderGenerator">Генератор синтетических заказов.</param>
/// <param name="configuration">Конфигурация параметров генерации.</param>
/// <param name="logger">Логгер gRPC-сервера.</param>
public class FoodDeliveryGrpcServer(
    OrderGenerator orderGenerator,
    IConfiguration configuration,
    ILogger<FoodDeliveryGrpcServer> logger) : OrderGrpcService.OrderGrpcServiceBase
{
    /// <inheritdoc />
    public override async Task GetOrdersStream(
        Empty request,
        IServerStreamWriter<OrdersBatchResponse> responseStream,
        ServerCallContext context)
    {
        var batchSize = Math.Max(1, configuration.GetValue("Generator:BatchSize", 10));
        var payloadLimit = Math.Max(1, configuration.GetValue("Generator:PayloadLimit", 50));
        var waitTime = Math.Max(0, configuration.GetValue("Generator:WaitTime", 1));

        logger.LogInformation(
            "Запущен gRPC-стрим генерации заказов: BatchSize={BatchSize}, PayloadLimit={PayloadLimit}, WaitTime={WaitTime}с.",
            batchSize,
            payloadLimit,
            waitTime);

        var counter = 0;

        try
        {
            while (counter < payloadLimit && !context.CancellationToken.IsCancellationRequested)
            {
                var currentBatchSize = Math.Min(batchSize, payloadLimit - counter);
                var generatedOrders = orderGenerator.GenerateBatch(currentBatchSize);
                counter += currentBatchSize;

                var isFinal = counter >= payloadLimit;
                var payload = new OrdersBatchResponse
                {
                    IsFinal = isFinal
                };

                foreach (var order in generatedOrders)
                {
                    payload.Orders.Add(MapToMessage(order));
                }

                await responseStream.WriteAsync(payload, context.CancellationToken);

                logger.LogInformation(
                    "Отправлен батч из {BatchCount} заказов (всего {Sent}/{Limit}, IsFinal={IsFinal}).",
                    currentBatchSize,
                    counter,
                    payloadLimit,
                    isFinal);

                if (!isFinal && waitTime > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(waitTime), context.CancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Клиент отключился от gRPC-стрима генерации заказов (отправлено {Sent}).", counter);
        }
    }

    private static OrderCreateUpdateMessage MapToMessage(OrderCreateUpdateDto dto)
    {
        var message = new OrderCreateUpdateMessage
        {
            CookedAt = Timestamp.FromDateTime(DateTime.SpecifyKind(dto.CookedAt.ToUniversalTime(), DateTimeKind.Utc)),
            DeliveredAt = dto.DeliveredAt.HasValue
                ? Timestamp.FromDateTime(DateTime.SpecifyKind(dto.DeliveredAt.Value.ToUniversalTime(), DateTimeKind.Utc))
                : null,
            ClientId = dto.ClientId,
            RestaurantId = dto.RestaurantId
        };

        foreach (var item in dto.Items)
        {
            message.Items.Add(new OrderItemMessage
            {
                DishId = item.DishId,
                Quantity = item.Quantity
            });
        }

        return message;
    }
}
