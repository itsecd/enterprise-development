var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("FoodDelivery", databaseName: "fooddelivery");

builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithReference(database)
    .WaitFor(database);

await builder.Build().RunAsync();
