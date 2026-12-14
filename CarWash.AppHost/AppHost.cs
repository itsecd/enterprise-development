var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var carWashDb = sqlServer.AddDatabase("CarWashDb");

var grpcGenerator = builder
    .AddProject<Projects.CarWash_Generator_Grpc>("carwash-generator-grpc",
        launchProfileName: null)
    .WithHttpsEndpoint(name: "https")
    .WithHttpHealthCheck("/health", endpointName: "https")
    .WithEnvironment("Generator__BatchSize", "5")
    .WithEnvironment("Generator__PayloadLimit", "20")
    .WithEnvironment("Generator__WaitTime", "1");

builder.AddProject<Projects.CarWash_Api_Host>("carwash-api")
    .WithReference(carWashDb)
    .WithReference(grpcGenerator)
    .WithEnvironment("Generator__Address", grpcGenerator.GetEndpoint("https"))
    .WaitFor(carWashDb)
    .WaitFor(grpcGenerator);

builder.Build().Run();