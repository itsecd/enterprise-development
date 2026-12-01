var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume();

var db = sqlServer.AddDatabase("TransportCompanyDb");

var api = builder.AddProject<Projects.TransportCompany_Api>("api")
    .WithReference(db)
    .WaitFor(db);

var generator = builder.AddProject<Projects.TransportCompany_Generator_Grpc>("transportcompany-generator")
    .WithHttpsEndpoint(5000)
    .WithEnvironment("Generator:BatchSize", "5")
    .WithEnvironment("Generator:PayloadLimit", "20")
    .WithEnvironment("Generator:WaitTime", "1");

api.WithReference(generator).WaitFor(generator);

builder.Build().Run();
