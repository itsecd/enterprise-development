using Confluent.Kafka;
using FoodDelivery.Api.ErrorHandling;
using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Contracts.Common;
using FoodDelivery.Application.Contracts.Customers;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Repositories;
using FoodDelivery.Infrastructure.EfCore;
using FoodDelivery.Infrastructure.EfCore.Repositories;
using FoodDelivery.Infrastructure.Kafka;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("fooddelivery")
    ?? throw new InvalidOperationException("Не задана строка подключения к MySQL.");

builder.Services.AddDbContext<FoodDeliveryDbContext>(options => options.UseMySQL(connectionString));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:5090")
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<IDishRepository, DishRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();

builder.Services.AddScoped<ICrudService<CategoryDto, CategoryRequest>, CategoryService>();
builder.Services.AddScoped<ICrudService<CustomerDto, CustomerRequest>, CustomerService>();
builder.Services.AddScoped<ICrudService<RestaurantDto, RestaurantRequest>, RestaurantService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

if (!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("kafka")))
{
    builder.AddKafkaConsumer<int, OrderRequest>("kafka",
        settings =>
        {
            settings.Config.GroupId = builder.Configuration["Kafka:ConsumerGroup"]
                ?? throw new InvalidOperationException("Не задана группа потребителей Kafka.");
            settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
            settings.Config.EnableAutoOffsetStore = false;
            settings.Config.ReconnectBackoffMs = 1000;
            settings.Config.ReconnectBackoffMaxMs = 10000;
        },
        consumerBuilder => consumerBuilder.SetValueDeserializer(new OrderRequestDeserializer()));
    builder.Services.AddHostedService<FoodDeliveryKafkaConsumer>();
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var database = scope.ServiceProvider.GetRequiredService<FoodDeliveryDbContext>();
    await database.Database.MigrateAsync();

    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("API службы доставки еды");
    });
}

app.MapControllers();
app.MapDefaultEndpoints();

app.Run();
