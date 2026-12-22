using System.Text.Json;
using System.Text.Json.Serialization;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Contracts.VehicleModels;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Application.Services;
using TransportCompany.Domain.Repositories;
using TransportCompany.Infrastructure.Repositories;
using TransportCompany.Infrastructure.Storage;
using TransportCompany.Server.ExceptionHandlers;

var builder = WebApplication.CreateBuilder(args);

static void ConfigureJsonOptions(JsonSerializerOptions options) =>
    options.Converters.Add(new JsonStringEnumConverter());

builder.Services.AddControllers()
    .AddJsonOptions(options => ConfigureJsonOptions(options.JsonSerializerOptions));
builder.Services.ConfigureHttpJsonOptions(options => ConfigureJsonOptions(options.SerializerOptions));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<InMemoryStorage>();
builder.Services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

builder.Services.AddSingleton<ICrudService<ClientRequest, ClientResponse>, ClientService>();
builder.Services.AddSingleton<ICrudService<DriverRequest, DriverResponse>, DriverService>();
builder.Services.AddSingleton<ICrudService<VehicleModelRequest, VehicleModelResponse>, VehicleModelService>();
builder.Services.AddSingleton<ICrudService<VehicleRequest, VehicleResponse>, VehicleService>();
builder.Services.AddSingleton<ICrudService<TripRequest, TripResponse>, TripService>();
builder.Services.AddSingleton<IAnalyticsService, AnalyticsService>();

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