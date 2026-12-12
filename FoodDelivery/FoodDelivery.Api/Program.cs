using System.Reflection;
using FoodDelivery.Api.Messaging;
using FoodDelivery.Application.Services;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var connectionString = builder.Configuration
    .GetConnectionString("food-delivery-db")
    ?? throw new InvalidOperationException(
        "Не задана строка подключения к базе данных");

builder.Services.AddDbContext<FoodDeliveryDbContext>(
    options =>
        options.UseMySql(
            connectionString,
            new MySqlServerVersion(
                new Version(8, 4, 0))));

builder.AddNatsClient("nats");

builder.Services.AddScoped<
    ICustomerRepository,
    EfCustomerRepository>();

builder.Services.AddScoped<
    IRestaurantRepository,
    EfRestaurantRepository>();

builder.Services.AddScoped<
    IDishCategoryRepository,
    EfDishCategoryRepository>();

builder.Services.AddScoped<
    IDishRepository,
    EfDishRepository>();

builder.Services.AddScoped<
    ICourierRepository,
    EfCourierRepository>();

builder.Services.AddScoped<
    IOrderRepository,
    EfOrderRepository>();

builder.Services.AddScoped<
    ICustomerService,
    CustomerService>();

builder.Services.AddScoped<
    IRestaurantService,
    RestaurantService>();

builder.Services.AddScoped<
    IDishCategoryService,
    DishCategoryService>();

builder.Services.AddScoped<
    IDishService,
    DishService>();

builder.Services.AddScoped<
    ICourierService,
    CourierService>();

builder.Services.AddScoped<
    IOrderService,
    OrderService>();

builder.Services.AddScoped<
    IAnalyticsService,
    AnalyticsService>();

builder.Services.AddSingleton<NatsConsumerState>();

builder.Services.AddHostedService<OrderNatsConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<FoodDeliveryDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");

app.MapGet("/ready", (NatsConsumerState state) =>
{
    return state.IsReady
        ? Results.Ok("NATS consumer is ready")
        : Results.StatusCode(
            StatusCodes.Status503ServiceUnavailable);
});

app.MapControllers();

app.Run();