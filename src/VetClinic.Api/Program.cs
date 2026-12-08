using System.Text.Json.Serialization;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using VetClinic.Api.Consumers;
using VetClinic.Api.ExceptionHandling;
using VetClinic.Application;
using VetClinic.Infrastructure.Postgres;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddVetClinicApplication();

builder.AddPostgresClinic("vetclinic");

var kafkaConnectionString = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS")
    ?? builder.Configuration.GetConnectionString("kafka");
if (!string.IsNullOrWhiteSpace(kafkaConnectionString))
{
    builder.Services.AddSingleton(new ConsumerConfig
    {
        BootstrapServers = kafkaConnectionString,
        GroupId = "vetclinic-api",
        AutoOffsetReset = AutoOffsetReset.Earliest,
        EnableAutoCommit = false,
        AllowAutoCreateTopics = true,
        BrokerAddressFamily = BrokerAddressFamily.V4
    });
    builder.Services.AddHostedService<AppointmentConsumer>();
}

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
    await app.Services.MigrateClinicDatabaseAsync();
}

app.MapControllers();
app.MapDefaultEndpoints();
app.Run();
