var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddSqlServer("sql")
    .AddDatabase("museumdb");

builder.AddProject<Projects.Museum_Api>("museum-api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();