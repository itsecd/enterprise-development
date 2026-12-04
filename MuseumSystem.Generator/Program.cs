using MuseumSystem.Generator.Application;
using MuseumSystem.Generator.Infrastructure;
using MuseumSystem.Generator.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Настройки генератора с валидацией при старте
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration(GeneratorOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Инфраструктура шины сообщений
builder.Services.AddSingleton<RabbitMqConnectionProvider>();
builder.Services.AddSingleton<IProducerService, RabbitMqTicketProducer>();

// Фоновая генерация (работает только при Generator:RunOnStartup = true)
builder.Services.AddHostedService<TicketGeneratorService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();
