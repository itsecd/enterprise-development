using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using TransportCompany.Contracts.Protos;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddGrpc();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapGrpcService<TripGeneratorService>();
app.Run();

sealed class TripGeneratorService(IConfiguration configuration, ILogger<TripGeneratorService> logger)
    : TripGenerator.TripGeneratorBase
{
    public override async Task GetTripsStream(
        Empty request,
        IServerStreamWriter<TripBatch> responseStream,
        ServerCallContext context)
    {
        var batchSize = configuration.GetValue("Generator:BatchSize", 5);
        var payloadLimit = configuration.GetValue("Generator:PayloadLimit", 20);
        var waitTime = configuration.GetValue("Generator:WaitTime", 1);

        if (batchSize <= 0 || payloadLimit < 0 || waitTime < 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Generator settings are invalid"));
        }

        var sent = 0;
        while (sent < payloadLimit && !context.CancellationToken.IsCancellationRequested)
        {
            var count = Math.Min(batchSize, payloadLimit - sent);
            var batch = new TripBatch { IsFinal = sent + count >= payloadLimit };
            for (var i = 0; i < count; i++)
            {
                batch.Trips.Add(Generate(sent + i));
            }

            await responseStream.WriteAsync(batch);
            sent += count;
            await Task.Delay(TimeSpan.FromSeconds(waitTime), context.CancellationToken);
        }

        logger.LogInformation("Generated {Count} trips", sent);
    }

    private static TripMessage Generate(int index) => new()
    {
        DriverId = index % 10 + 1,
        VehicleId = index % 10 + 1,
        ClientId = index % 10 + 1,
        Origin = "Москва",
        Destination = "Санкт-Петербург",
        Date = Timestamp.FromDateTime(DateTime.UtcNow.AddDays(index)),
        CargoWeight = 1 + index % 20,
        TransportationCost = 10000 + index * 500,
        Status = index % 3
    };
}
