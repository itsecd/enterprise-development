using FoodDelivery.Generator;
using FoodDelivery.Generator.RabbitMq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRabbitMQClient("fooddelivery-rabbitmq");

builder.Services.AddOptions<OrderGeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(
        options => options.BatchSize > 0,
        "Generator:BatchSize должен быть больше нуля")
    .Validate(
        options => options.PayloadLimit > 0,
        "Generator:PayloadLimit должен быть больше нуля")
    .Validate(
        options => options.WaitTimeSeconds >= 0,
        "Generator:WaitTimeSeconds должен быть неотрицательным")
    .Validate(
        options => options.MaxCustomerId > 0,
        "Generator:MaxCustomerId должен быть больше нуля")
    .Validate(
        options => options.RestaurantId > 0,
        "Generator:RestaurantId должен быть больше нуля")
    .Validate(
        options => options.DishIds.Length > 0
            && options.DishIds.All(id => id > 0)
            && options.DishIds.Distinct().Count() == options.DishIds.Length,
        "Generator:DishIds должен содержать уникальные положительные идентификаторы блюд")
    .ValidateOnStart();

builder.Services.AddSingleton<OrderGenerator>();
builder.Services.AddSingleton<IOrderPublisher, RabbitMqOrderPublisher>();
builder.Services.AddHostedService<OrderGeneratorService>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.Run();