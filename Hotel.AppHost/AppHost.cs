using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql");
var hotelDb = mysql.AddDatabase("hoteldb");

var migrationService = builder.AddProject<Projects.Hotel_MigrationService>("migrationservice")
    .WithReference(hotelDb)
    .WaitFor(hotelDb);

var apiService = builder.AddProject<Projects.Hotel_WebApi>("apiservice")
    .WithReference(hotelDb)
    .WaitForCompletion(migrationService)
    .WithExternalHttpEndpoints();

var startGenerator = builder.Configuration.GetValue<bool>("App:StartGenerator", true);

if (startGenerator)
{
    builder.AddProject<Projects.Hotel_Generator_Grpc_Host>("generator")
        .WithReference(apiService)
        .WaitFor(apiService);
}

var client = builder.AddProject<Projects.Hotel_ClientUI>("clientui")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();