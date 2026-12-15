using System.Text;
using FoodDelivery.Contracts.Grpc;
using FoodDelivery.Generator;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(
    builder.Configuration.GetSection(GeneratorOptions.SectionName));

builder.Services.AddSingleton<OrderContractFaker>();

builder.Services.AddGrpcClient<OrderIngestion.OrderIngestionClient>(options =>
{
    options.Address = new Uri("https://fooddelivery-api");
})
.AddServiceDiscovery();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();