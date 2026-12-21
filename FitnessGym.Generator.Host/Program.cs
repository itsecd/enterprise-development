using System.Text;
using FitnessGym.Contracts.Grpc;
using FitnessGym.Generator;
using FitnessGym.Generator.Host;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(builder.Configuration.GetSection(GeneratorOptions.SectionName));
builder.Services.AddSingleton<TrainingSessionGenerator>();

builder.Services.AddGrpcClient<SessionImportGrpc.SessionImportGrpcClient>((provider, options) =>
{
    var generatorOptions = provider.GetRequiredService<IOptions<GeneratorOptions>>().Value;

    options.Address = new Uri(generatorOptions.ServerAddress);
});

builder.Services.AddHostedService<SessionImportWorker>();

await builder.Build().RunAsync();
