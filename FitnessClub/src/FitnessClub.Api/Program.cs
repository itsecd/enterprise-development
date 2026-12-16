using System.Text.Json.Serialization;
using FitnessClub.Api.ExceptionHandlers;
using FitnessClub.Application;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.EfCore;
using FitnessClub.Infrastructure.EfCore.Persistence;
using FitnessClub.Infrastructure.Kafka;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.AddServiceDefaults();

builder.AddMySqlDbContext<FitnessClubDbContext>("fitnessclub-db");
builder.Services.AddEfCoreStorage();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddApplication();

builder.AddKafkaProducer<string, string>("kafka");
builder.Services
    .AddKafkaConfiguration(builder.Configuration)
    .AddEntityEventPublisher<BookingDto>(KafkaStreams.Bookings);

builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapControllers();

app.Run();
