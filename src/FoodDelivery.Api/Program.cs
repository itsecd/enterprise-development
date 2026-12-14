using FoodDelivery.Api;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.AddNpgsqlDbContext<FoodDeliveryDbContext>("FoodDelivery");
if (!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
{
    builder.AddNatsClient("nats");
    builder.Services.AddScoped<DeliveryImporter>();
    builder.Services.AddHostedService<DeliveryConsumer>();
}

builder.Services.AddScoped<IRepository<Client>, ClientRepository>();
builder.Services.AddScoped<IRepository<Restaurant>, RestaurantRepository>();
builder.Services.AddScoped<IRepository<DishCategory>, CategoryRepository>();
builder.Services.AddScoped<IRepository<Dish>, DishRepository>();
builder.Services.AddScoped<IRepository<Order>, OrderRepository>();
builder.Services.AddScoped<IRepository<OrderItem>, OrderItemRepository>();

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FoodDeliveryDbContext>();
    await context.Database.MigrateAsync();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Food Delivery API v1"));
app.MapControllers();
app.MapDefaultEndpoints();
await app.RunAsync();
