using System.Text.Json.Serialization;
using TransportCompany.Application.Services;
using TransportCompany.Domain.Repositories;
using TransportCompany.Infrastructure.Repositories;
using TransportCompany.Infrastructure.Storage;
using TransportCompany.Server.ExceptionHandlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<InMemoryStorage>();
builder.Services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

builder.Services.AddSingleton<ClientService>();
builder.Services.AddSingleton<DriverService>();
builder.Services.AddSingleton<VehicleModelService>();
builder.Services.AddSingleton<VehicleService>();
builder.Services.AddSingleton<TripService>();
builder.Services.AddSingleton<AnalyticsService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TransportCompany API v1");
    });
}

app.MapControllers();

app.Run();