var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql").WithDataVolume("hotel-mysql-data");

var hotelDb = mysql.AddDatabase("HotelDb");

var nats = builder.AddNats("nats").WithJetStream();

builder.AddContainer("nui", "ghcr.io/nats-nui/nui")
    .WithReference(nats)
    .WithHttpEndpoint(targetPort: 31311)
    .WaitFor(nats);

var api = builder.AddProject<Projects.Hotel_Api_Host>("hotel-api", launchProfileName: "https")
    .WithEndpoint("https", endpoint => endpoint.Port = 7100)
    .WithEndpoint("http", endpoint => endpoint.Port = 5121)
    .WithReference(hotelDb)
    .WithReference(nats)
    .WaitFor(hotelDb)
    .WaitFor(nats);

builder.AddProject<Projects.Hotel_Wasm>("hotel-wasm", launchProfileName: "https")
    .WithEndpoint("https", endpoint => endpoint.Port = 7102)
    .WithEndpoint("http", endpoint => endpoint.Port = 5081)
    .WithReference(api)
    .WaitFor(api);

builder.AddProject<Projects.Hotel_Generator_Nats_Host>("hotel-generator-nats-host")
    .WithReference(nats)
    .WaitFor(nats);

builder.Build().Run();