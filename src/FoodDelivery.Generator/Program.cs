using FoodDelivery.Generator;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddNatsClient("nats");
builder.Services.AddHostedService<GeneratorWorker>();
await builder.Build().RunAsync();
