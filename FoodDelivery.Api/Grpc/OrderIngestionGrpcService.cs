using FoodDelivery.Application.Services;
using FoodDelivery.Contracts.Grpc;
using FoodDelivery.Contracts.Orders;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace FoodDelivery.Api.Grpc;

/// <summary>
/// gRPC-сервис для потокового приёма и сохранения заказов от генератора данных.
/// </summary>
public class OrderIngestionGrpcService(
    IOrderService orderService,
    IClientService clientService,
    IDishService dishService,
    ILogger<OrderIngestionGrpcService> logger) : OrderIngestion.OrderIngestionBase
{
    /// <summary>
    /// Возвращает актуальные идентификаторы клиентов и блюд по ресторанам.
    /// </summary>
    public override async Task<ReferenceDataResponse> GetReferenceData(
        Empty request,
        ServerCallContext context)
    {
        var clients = await clientService.GetAllAsync(context.CancellationToken);
        var dishes = await dishService.GetAllAsync(context.CancellationToken);

        var response = new ReferenceDataResponse();
        response.ClientIds.AddRange(clients.Select(c => c.Id));

        var groupedDishes = dishes
            .GroupBy(d => d.RestaurantId)
            .Select(g =>
            {
                var info = new RestaurantDishesInfo { RestaurantId = g.Key };
                info.DishIds.AddRange(g.Select(d => d.Id));
                return info;
            });

        response.Restaurants.AddRange(groupedDishes);
        return response;
    }

    /// <summary>
    /// Принимает поток контрактов заказов и сохраняет их в базу данных.
    /// </summary>
    public override async Task<OrderStreamResponse> StreamOrders(
        IAsyncStreamReader<OrderContractRequest> requestStream,
        ServerCallContext context)
    {
        var receivedCount = 0;
        var savedCount = 0;
        var failedCount = 0;
        string? firstError = null;

        logger.LogInformation("Открыт gRPC-поток для приёма сгенерированных заказов.");

        await foreach (var request in requestStream.ReadAllAsync(context.CancellationToken))
        {
            receivedCount++;
            try
            {
                var dto = request.ToDto();
                var created = await orderService.CreateAsync(dto, context.CancellationToken);
                savedCount++;

                logger.LogInformation(
                    "gRPC [#{Index}]: сохранён заказ Id = {OrderId} (Клиент = {ClientId}, Ресторан = {RestaurantId}, Сумма = {TotalPrice}).",
                    receivedCount,
                    created.Id,
                    created.ClientId,
                    created.RestaurantId,
                    created.TotalPrice);
            }
            catch (Exception ex)
            {
                failedCount++;
                firstError ??= ex.Message;
                logger.LogWarning(ex, "gRPC [#{Index}]: не удалось сохранить заказ из потока.", receivedCount);
            }
        }

        logger.LogInformation(
            "gRPC-поток завершён. Получено: {Received}, сохранено: {Saved}, ошибок: {Failed}.",
            receivedCount,
            savedCount,
            failedCount);

        var summary = failedCount == 0
            ? $"Поток обработан: сохранено {savedCount} из {receivedCount} заказов."
            : $"Поток обработан: сохранено {savedCount} из {receivedCount} заказов. Причина ошибки: {firstError}";

        return new OrderStreamResponse
        {
            ReceivedCount = receivedCount,
            SavedCount = savedCount,
            FailedCount = failedCount,
            Message = summary
        };
    }
}