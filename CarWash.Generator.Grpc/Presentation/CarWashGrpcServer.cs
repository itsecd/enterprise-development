using CarWash.Application.Contracts.Orders;
using CarWash.Application.Contracts.Protos;
using CarWash.Generator.Grpc.Domain;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CarWash.Generator.Grpc.Presentation;

/// <summary>
/// Передаёт сгенерированные заказы клиенту по gRPC
/// </summary>
/// <param name="configuration">
/// Настройки размера пачки, общего количества заказов и интервала отправки
/// </param>
public sealed class CarWashGrpcServer(IConfiguration configuration)
    : OrderGrpcService.OrderGrpcServiceBase
{
    /// <summary>
    /// Генерирует заказы и отправляет их пачками в серверном потоке gRPC
    /// </summary>
    public override async Task GetOrdersStream(
        Empty request,
        IServerStreamWriter<OrderStreamResponse> responseStream,
        ServerCallContext context)
    {
        var batchSize = configuration.GetValue<int>("Generator:BatchSize");
        var payloadLimit = configuration.GetValue<int>("Generator:PayloadLimit");
        var waitTime = configuration.GetValue<int>("Generator:WaitTime");

        if (batchSize <= 0 || payloadLimit <= 0 || waitTime < 0)
        {
            throw new RpcException(new Status(
                StatusCode.FailedPrecondition,
                "Некорректная конфигурация генератора заказов"));
        }

        var remaining = payloadLimit;

        while (remaining > 0)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var orders = OrderGenerator.Generate(Math.Min(batchSize, remaining));
            remaining -= orders.Count;

            var response = new OrderStreamResponse { IsFinal = remaining == 0 };
            response.Orders.AddRange(orders.Select(Map));

            await responseStream.WriteAsync(response);

            if (!response.IsFinal)
            {
                await Task.Delay(TimeSpan.FromSeconds(waitTime), context.CancellationToken);
            }
        }
    }

    /// <summary>
    /// Преобразует контракт заказа в protobuf-сообщение и переводит время начала в UTC
    /// </summary>
    private static OrderCreateUpdateMessage Map(OrderCreateUpdateDto order) =>
        new()
        {
            CarId = order.CarId,
            ProcedureId = order.ProcedureId,
            StartTime = Timestamp.FromDateTime(order.StartTime.ToUniversalTime()),
            WashBoxNumber = order.WashBoxNumber
        };
}