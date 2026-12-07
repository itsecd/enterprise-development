using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using TransportCompany.Contracts.Dto;
using TransportCompany.Contracts.Interfaces;
using TransportCompany.Contracts.Protos;
using TransportCompany.Domain.Enums;

namespace TransportCompany.Api.Grpc;

internal sealed class TripGeneratorClient(
    TripGenerator.TripGeneratorClient client,
    IServiceScopeFactory scopeFactory,
    ILogger<TripGeneratorClient> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var call = client.GetTripsStream(new Empty(), cancellationToken: stoppingToken);
                await foreach (var batch in call.ResponseStream.ReadAllAsync(stoppingToken))
                {
                    using var scope = scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<ITripService>();
                    await service.ReceiveAsync(batch.Trips.Select(Map), stoppingToken);
                    logger.LogInformation("Received {Count} generated trips", batch.Trips.Count);

                    if (batch.IsFinal)
                    {
                        logger.LogInformation("Generator finished the current stream");
                        break;
                    }
                }

                logger.LogInformation("gRPC stream finished, reconnecting");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (RpcException ex)
            {
                logger.LogWarning(ex, "Generator stream failed, retrying");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while receiving generated trips, retrying");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private static TripEditDto Map(TripMessage message) => new()
    {
        DriverId = message.DriverId,
        VehicleId = message.VehicleId,
        ClientId = message.ClientId,
        Origin = message.Origin,
        Destination = message.Destination,
        Date = message.Date.ToDateTime(),
        CargoWeight = message.CargoWeight,
        TransportationCost = (decimal)message.TransportationCost,
        Status = (TripStatus)message.Status
    };
}
