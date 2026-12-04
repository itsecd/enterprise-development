using FoodDelivery.Generator;
using FoodDelivery.Generator.Rabbitmq.Infrastructure;
using FoodDelivery.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddGeneratorServices<RabbitMqProducer>();
builder.AddRabbitMQClient("rabbitmq");

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseGeneratorServices();
app.MapDefaultEndpoints();
app.Run();
