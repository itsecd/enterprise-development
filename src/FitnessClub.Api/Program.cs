using FitnessClub.Api.Middleware;
using FitnessClub.Application.Services;
using FitnessClub.Contracts.Services;
using FitnessClub.Infrastructure.SqlServer;
using FitnessClub.ServiceDefaults;
using Microsoft.OpenApi;
using FitnessClub.Contracts.Grpc;
using FitnessClub.Api.Messaging;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// HTTP/1.1 для REST API и HTTP/2 для gRPC на одном endpoint.
builder.WebHost.ConfigureKestrel(options =>
    options.ConfigureEndpointDefaults(endpoint => endpoint.Protocols = HttpProtocols.Http1AndHttp2));

builder.AddServiceDefaults();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

builder.Services.AddControllers();
builder.Services.AddGrpc();
builder.Services.AddSingleton<KafkaBookingProducer>();
builder.Services.AddHostedService<KafkaBookingConsumer>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FitnessClub API",
        Version = "v1"
    });

    var xmlPath = Path.Combine(AppContext.BaseDirectory, "FitnessClub.Api.xml");
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.AddSqlServerDbContext<FitnessClubDbContext>("fitnessclub");
builder.Services.AddSqlServerInfrastructure();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ISpecializationService, SpecializationService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FitnessClub API v1"));

app.MapControllers();
app.MapGrpcService<BookingIngestionService>();
app.MapDefaultEndpoints();

app.Run();
