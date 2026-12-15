var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("sql-password", secret: true);

var sqlServer = builder.AddSqlServer("sqlserver", password: sqlPassword, port: 2433);
var sqlDb = sqlServer.AddDatabase("food-delivery-db");

var batchSize = builder.Configuration["GeneratorBatchSize"] ?? "10";
var payloadLimit = builder.Configuration["GeneratorPayloadLimit"] ?? "50";
var waitTime = builder.Configuration["GeneratorWaitTime"] ?? "1";

var grpcGenerator = builder.AddProject<Projects.FoodDelivery_Generator_Grpc>("fooddelivery-generator-grpc")
    .WithEnvironment("Generator__BatchSize", batchSize)
    .WithEnvironment("Generator__PayloadLimit", payloadLimit)
    .WithEnvironment("Generator__WaitTime", waitTime);

builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithEnvironment("BusType", "gRPC")
    .WithReference(sqlDb, "Database")
    .WaitFor(sqlDb)
    .WithReference(grpcGenerator)
    .WaitFor(grpcGenerator);

builder.Build().Run();
