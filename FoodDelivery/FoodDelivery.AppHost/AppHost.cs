var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.4")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var database = mysql.AddDatabase("food-delivery-db", "food_delivery");

var nats = builder.AddNats("nats");

builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats);

builder.Build().Run();