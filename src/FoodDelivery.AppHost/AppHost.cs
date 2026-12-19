var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("FoodDelivery", databaseName: "fooddelivery");

var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume();

var api = builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(database);

builder.AddProject<Projects.FoodDelivery_Generator>("generator")
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(api);

await builder.Build().RunAsync();
