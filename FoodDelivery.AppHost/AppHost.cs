var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var foodDeliveryDb = postgres.AddDatabase("fooddeliverydb");

var api = builder.AddProject<Projects.FoodDelivery_Api>("fooddelivery-api")
    .WithReference(foodDeliveryDb)
    .WaitFor(foodDeliveryDb);

builder.AddProject<Projects.FoodDelivery_Generator>("fooddelivery-generator")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();