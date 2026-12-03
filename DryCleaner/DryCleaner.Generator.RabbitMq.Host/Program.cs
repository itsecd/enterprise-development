using DryCleaner.Generator.Options;
using DryCleaner.Generator.RabbitMq.Host;
using DryCleaner.Generator.RabbitMq.Host.Options;
using DryCleaner.Generator.Services;
using DryCleaner.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("drycleaner-rabbitmq");

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .ValidateDataAnnotations()
    .Validate(options => options.ClientIds.All(id => id > 0) && options.ProductIds.All(id => id > 0),
        "Client and product identifiers must be positive.")
    .ValidateOnStart();

builder.Services.AddOptions<RabbitMqOptions>()
    .BindConfiguration("RabbitMq")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddScoped<IProducerService, DryCleanerRabbitMqProducer>();
builder.Services.AddHostedService<GeneratorService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
