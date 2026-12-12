var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.4")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var database = mysql.AddDatabase(
    "food-delivery-db",
    "food_delivery");

var nats = builder.AddNats("nats");

const string ordersSubject =
    "fooddelivery.orders.create";

var api = builder
    .AddProject<Projects.FoodDelivery_Api>(
        "food-delivery-api")
    .WithReference(database)
    .WithReference(nats)
    .WithEnvironment(
        "Nats__Subject",
        ordersSubject)
    .WithHttpHealthCheck("/ready")
    .WaitFor(database)
    .WaitFor(nats);

builder
    .AddProject<Projects.FoodDelivery_Generator>(
        "food-delivery-generator")
    .WithReference(nats)
    .WithEnvironment(
        "Nats__Subject",
        ordersSubject)
    .WaitFor(nats)
    .WaitFor(api);

builder.Build().Run();