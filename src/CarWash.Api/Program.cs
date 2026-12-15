using System.Text.Json.Serialization;
using CarWash.Application.Services;
using CarWash.Contracts.Interfaces;
using CarWash.Infrastructure.EfCore;
using Scalar.AspNetCore;
using CarWash.Api.Messaging;
using CarWash.Contracts.Messaging;

using MySqlConnector;


Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

builder.AddMySqlDataSource("carwashdb", settings =>
{
    if (!string.IsNullOrEmpty(settings.ConnectionString))
    {
        var connectionStringBuilder = new MySqlConnectionStringBuilder(settings.ConnectionString)
        {
            AllowUserVariables = true,
            UseAffectedRows = false
        };
        settings.ConnectionString = connectionStringBuilder.ConnectionString;
    }
});

builder.AddNatsClient(OrderMessaging.NatsResourceName);

builder.Services.AddEfCoreInfrastructure();

builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IOrderContractService, OrderContractService>();
builder.Services.AddHostedService<OrderContractConsumer>();

var app = builder.Build();

await app.Services.ApplyMigrationsAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.MapDefaultEndpoints();

app.Run();
