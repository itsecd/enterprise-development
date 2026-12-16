using FoodDelivery.Generator.Options;
using FoodDelivery.Generator.Services;
using FoodDelivery.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(builder.Configuration.GetSection("Generator"));
builder.Services.AddScoped<OrderContractGenerator>();
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapGrpcService<OrderGrpcGeneratorService>();

await app.RunAsync();
