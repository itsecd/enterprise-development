using DryCleaner.Contracts.Protos;
using DryCleaner.Generator.Grpc.Host.Options;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace DryCleaner.Generator.Grpc.Host.Services;

/// <summary>
/// Служба потоковой передачи сгенерированных заказов
/// </summary>
/// <param name="generator">Генератор случайных заказов</param>
/// <param name="logger">Логгер службы потоковой передачи</param>
/// <param name="options">Настройки потоковой передачи заказов</param>
public class OrderStreamingService(
    OrderGenerator generator,
    ILogger<OrderStreamingService> logger,
    IOptions<OrderStreamingOptions> options)
    : OrderGrpcService.OrderGrpcServiceBase
{
    /// <inheritdoc />
    public override async Task OrderGetStream(
        OrderGetStreamRequest request,
        IServerStreamWriter<OrderGetStreamResponse> responseStream,
        ServerCallContext context)
    {
        if (request.ClientIds.Count == 0 ||
            request.ItemIds.Count == 0 ||
            request.ClientIds.Any(id => id <= 0) ||
            request.ItemIds.Any(id => id <= 0))
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Необходимо передать корректные идентификаторы клиентов и изделий"));
        }

        var settings = options.Value;

        logger.LogInformation("Начата потоковая передача заказов");

        for (var i = 0; i < settings.BatchCount; i++)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var orders = generator.Generate(
                request.ClientIds,
                request.ItemIds,
                settings.BatchSize);

            var response = new OrderGetStreamResponse
            {
                IsFinal = i == settings.BatchCount - 1
            };

            foreach (var order in orders)
            {
                response.Orders.Add(new OrderResponse
                {
                    ClientId = order.ClientId,
                    ItemId = order.ItemId,
                    CompletionDays = order.CompletionDays,
                    Status = order.Status
                });
            }

            await responseStream.WriteAsync(response);

            logger.LogInformation(
                "Отправлен пакет {BatchNumber} из {BatchCount}",
                i + 1,
                settings.BatchCount);

            if (!response.IsFinal)
            {
                await Task.Delay(
                    settings.DelayMilliseconds,
                    context.CancellationToken);
            }
        }

        logger.LogInformation("Потоковая передача заказов завершена");
    }
}