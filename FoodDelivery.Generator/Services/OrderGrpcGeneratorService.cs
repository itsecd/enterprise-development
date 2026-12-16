using FoodDelivery.Application.Contracts.Protos;
using FoodDelivery.Generator.Options;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator.Services;

/// <summary>
/// gRPC-сервис потоковой генерации и отправки заказов
/// </summary>
public class OrderGrpcGeneratorService(
    OrderContractGenerator generator,
    IOptions<GeneratorOptions> options,
    ILogger<OrderGrpcGeneratorService> logger) : OrderGeneratorService.OrderGeneratorServiceBase
{
    /// <summary>
    /// Потоковая отправка сгенерированных партий заказов клиенту
    /// </summary>
    public override async Task GetOrderStream(
        Empty request,
        IServerStreamWriter<OrderBatchMessage> responseStream,
        ServerCallContext context)
    {
        var settings = options.Value;
        if (settings.BatchSize <= 0 || settings.PayloadLimit <= 0 || settings.WaitTime < 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректные параметры конфигурации генератора"));
        }

        logger.LogInformation(
            "Запуск генерации {PayloadLimit} заказов пачками по {BatchSize} с интервалом {WaitTime} с",
            settings.PayloadLimit,
            settings.BatchSize,
            settings.WaitTime);

        var sent = 0;
        try
        {
            while (sent < settings.PayloadLimit && !context.CancellationToken.IsCancellationRequested)
            {
                var count = Math.Min(settings.BatchSize, settings.PayloadLimit - sent);
                var orders = generator.GenerateBatch(count);
                sent += count;

                var batch = new OrderBatchMessage
                {
                    IsFinal = sent >= settings.PayloadLimit
                };
                batch.Orders.AddRange(orders);

                await responseStream.WriteAsync(batch, context.CancellationToken);
                logger.LogInformation("Отправлена пачка из {Count} заказов (всего {Sent}/{Total})", count, sent, settings.PayloadLimit);

                if (!batch.IsFinal && settings.WaitTime > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), context.CancellationToken);
                }
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Клиент {Peer} прервал чтение gRPC-потока", context.Peer);
        }
    }
}
