using BeautySalon.Generator;
using BeautySalon.Generator.RabbitMq.Infrastructure;
using BeautySalon.Generator.RabbitMq.Options;
using BeautySalon.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("beautysalon-rabbitmq");

builder.Services.AddOptions<RabbitMqProducerOptions>()
    .BindConfiguration(RabbitMqProducerOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddGeneratorServices<BeautySalonRabbitMqProducer>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseGeneratorServices();

app.Run();
