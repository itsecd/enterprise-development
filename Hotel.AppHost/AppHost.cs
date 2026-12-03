var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql");
var hotelDb = mysql.AddDatabase("hoteldb");

var rabbitmq = builder.AddRabbitMQ("messaging")
    .WithManagementPlugin();

builder.AddDotnetProject("hotel-api", "../Hotel.API/Hotel.API.csproj")
    .WithReference(hotelDb)
    .WithReference(rabbitmq)
    .WaitFor(hotelDb)
    .WaitFor(rabbitmq)
    .WithUrlForEndpoint("https", url =>
    {
        url.DisplayText = "Scalar API";
        url.Url = "/scalar/v1";
    });

builder.AddDotnetProject("hotel-generator", "../Hotel.Generator/Hotel.Generator.csproj")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

builder.Build().Run();
