using DryCleaning.Contracts.Grpc;
using DryCleaning.DataGenerator.Options;
using DryCleaning.DataGenerator.Services;
using DryCleaning.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(
    builder.Configuration.GetSection(GeneratorOptions.SectionName));

builder.Services.AddSingleton<DryCleaningContractGenerator>();

builder.Services.AddGrpcClient<DryCleaningIngestion.DryCleaningIngestionClient>(client =>
{
    client.Address = new Uri("https+http://drycleaning-api");
});

builder.Services.AddHostedService<DryCleaningGrpcIngestionWorker>();

var host = builder.Build();
host.Run();