using System.Text;
using FitnessGym.Contracts.Grpc;
using FitnessGym.Generator;
using FitnessGym.Generator.Host;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(builder.Configuration.GetSection(GeneratorOptions.SectionName));
builder.Services.AddSingleton<TrainingSessionGenerator>();

builder.Services.AddGrpcClient<SessionImportGrpc.SessionImportGrpcClient>(options =>
{
    options.Address = new Uri("https://fitnessgym-api");
});

builder.Services.AddHostedService<SessionImportWorker>();

await builder.Build().RunAsync();
