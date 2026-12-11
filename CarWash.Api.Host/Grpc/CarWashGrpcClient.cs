using CarWash.Application.Contracts;
using CarWash.Application.Contracts.Orders;
using CarWash.Application.Contracts.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CarWash.Api.Host.Grpc;

/// <summary>
/// Получает сгенерированные заказы по gRPC и передаёт их в службу заказов.
/// </summary>
public sealed class CarWashGrpcClient(
    OrderGrpcService.OrderGrpcServiceClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<CarWashGrpcClient> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var saved = 0;
        var skipped = 0;

        try
        {
            using var call = client.GetOrdersStream(
                new Empty(),
                cancellationToken: stoppingToken);

            await foreach (var batch in call.ResponseStream.ReadAllAsync(stoppingToken))
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var orderService = scope.ServiceProvider.GetRequiredService<
                    IApplicationService<OrderDto, OrderCreateUpdateDto, int>>();

                foreach (var message in batch.Orders)
                {
                    stoppingToken.ThrowIfCancellationRequested();

                    var order = new OrderCreateUpdateDto(
                        message.CarId,
                        message.ProcedureId,
                        message.StartTime.ToDateTime().ToLocalTime(),
                        message.WashBoxNumber);

                    try
                    {
                        await orderService.Create(order);
                        saved++;
                    }
                    catch (KeyNotFoundException ex)
                    {
                        skipped++;
                        logger.LogWarning(
                            ex,
                            "Skipped order for car {CarId} and procedure {ProcedureId}",
                            order.CarId,
                            order.ProcedureId);
                    }
                }

                if (batch.IsFinal)
                {
                    logger.LogInformation(
                        "gRPC import complete. Saved {Saved} orders, skipped {Skipped}",
                        saved,
                        skipped);
                    return;
                }
            }

            logger.LogWarning(
                "gRPC stream ended before the final batch. Saved {Saved} orders",
                saved);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (RpcException ex) when (
            ex.StatusCode == StatusCode.Cancelled && stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "gRPC order import failed after saving {Saved} orders", saved);
        }
    }
}