using DryCleaning.Contracts.Grpc;
using DryCleaning.DataGenerator.Options;
using DryCleaning.DataGenerator.Services;
using DryCleaning.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(
    builder.Configuration.GetSection(GeneratorOptions.SectionName));

builder.Services.AddSingleton<DryCleaningContractGenerator>();

var apiAddress = builder.Configuration["services:drycleaning-api:https:0"]
    ?? builder.Configuration["services:drycleaning-api:http:0"]
    ?? "https://localhost:7047";

builder.Services.AddGrpcClient<DryCleaningIngestion.DryCleaningIngestionClient>(client =>
{
    client.Address = new Uri(apiAddress);
});

builder.Services.AddHostedService<DryCleaningGrpcIngestionWorker>();

var host = builder.Build();
host.Run();