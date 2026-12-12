var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume();

var db = sqlServer.AddDatabase("TransportCompanyDb");

var api = builder.AddProject<Projects.TransportCompany_Api>("api", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithReference(db)
    .WaitFor(db);

var generator = builder.AddProject<Projects.TransportCompany_Generator_Grpc>("transportcompany-generator")
    .WithEnvironment("Generator:BatchSize", "5")
    .WithEnvironment("Generator:PayloadLimit", "20")
    .WithEnvironment("Generator:WaitTime", "1");

api.WithReference(generator).WaitFor(generator);

var client = builder.AddProject<Projects.TransportCompany_Client>("client", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

api.WithEnvironment("Client__Origin", client.GetEndpoint("https"));

builder.Build().Run();
