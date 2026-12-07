using Google.Protobuf.WellKnownTypes;
using Bogus;
using Grpc.Core;
using TransportCompany.Contracts.Protos;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddGrpc();

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapGrpcService<TripGeneratorService>();
app.Run();

internal sealed class TripGeneratorService(IConfiguration configuration, ILogger<TripGeneratorService> logger)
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
                batch.Trips.Add(Generate());
            }

            await responseStream.WriteAsync(batch);
            sent += count;
            await Task.Delay(TimeSpan.FromSeconds(waitTime), context.CancellationToken);
        }

        logger.LogInformation("Generated {Count} trips", sent);
    }

    private static readonly Faker<TripMessage> _tripFaker = new Faker<TripMessage>()
        .RuleFor(trip => trip.DriverId, faker => faker.Random.Int(1, 10))
        .RuleFor(trip => trip.VehicleId, faker => faker.Random.Int(1, 10))
        .RuleFor(trip => trip.ClientId, faker => faker.Random.Int(1, 10))
        .RuleFor(trip => trip.Origin, faker => faker.Address.City())
        .RuleFor(trip => trip.Destination, faker => faker.Address.City())
        .RuleFor(
            trip => trip.Date,
            faker => Timestamp.FromDateTime(faker.Date.Soon(30).ToUniversalTime()))
        .RuleFor(trip => trip.CargoWeight, faker => faker.Random.Double(0.1, 100))
        .RuleFor(trip => trip.TransportationCost, faker => faker.Random.Double(1000, 100000))
        .RuleFor(trip => trip.Status, faker => faker.Random.Int(0, 2));

    private static TripMessage Generate() => _tripFaker.Generate();
}
