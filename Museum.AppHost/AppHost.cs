var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddSqlServer("sql")
    .WithDataVolume()
    .AddDatabase("museumdb");

builder.AddDotnetProject("museum-api", "../Museum.Api/Museum.Api.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
