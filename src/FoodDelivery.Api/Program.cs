using FoodDelivery.Api;
using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DataSeeder>();
builder.Services.AddSingleton<Lock>();
builder.Services.AddSingleton<IRepository<Client>, ClientRepository>();
builder.Services.AddSingleton<IRepository<Restaurant>, RestaurantRepository>();
builder.Services.AddSingleton<IRepository<DishCategory>, CategoryRepository>();
builder.Services.AddSingleton<IRepository<Dish>, DishRepository>();
builder.Services.AddSingleton<IRepository<Order>, OrderRepository>();
builder.Services.AddSingleton<IRepository<OrderItem>, OrderItemRepository>();

builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<RestaurantService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<DishService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<OrderItemService>();
builder.Services.AddScoped<AnalyticsService>();

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Food Delivery API v1"));
app.MapControllers();
app.Run();
