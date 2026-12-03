using System.Reflection;
using System.Text.Json.Serialization;
using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using FoodDelivery.Infrastructure.EfCore;
using FoodDelivery.Infrastructure.EfCore.Repositories;
using FoodDelivery.ServiceDefaults;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("fooddeliverydb")
    ?? throw new InvalidOperationException("Строка подключения 'fooddeliverydb' не настроена");

builder.Services.AddDbContext<FoodDeliveryDbContext>(options => options.UseMySQL(connectionString));

builder.Services.AddScoped<IRepository<DishCategory, int>, DishCategoryEfCoreRepository>();
builder.Services.AddScoped<IRepository<Restaurant, int>, RestaurantEfCoreRepository>();
builder.Services.AddScoped<IRepository<Dish, int>, DishEfCoreRepository>();
builder.Services.AddScoped<IRepository<Customer, int>, CustomerEfCoreRepository>();
builder.Services.AddScoped<IRepository<Courier, int>, CourierEfCoreRepository>();
builder.Services.AddScoped<IRepository<Order, int>, OrderEfCoreRepository>();
builder.Services.AddScoped<IRepository<OrderItem, int>, OrderItemEfCoreRepository>();

builder.Services.AddScoped<IDishCategoryService, DishCategoryService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IApplicationService<DishDto, DishCreateUpdateDto, int>, DishService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICourierService, CourierService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IApplicationService<OrderItemDto, OrderItemCreateUpdateDto, int>, OrderItemService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var assembly = Assembly.GetExecutingAssembly();
    var xmlFile = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml");
    if (File.Exists(xmlFile))
    {
        options.IncludeXmlComments(xmlFile);
    }

    foreach (var refAssembly in assembly.GetReferencedAssemblies())
    {
        if (refAssembly.Name!.StartsWith("System.") || refAssembly.Name.StartsWith("Microsoft."))
        {
            continue;
        }

        var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{refAssembly.Name}.xml");
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    }
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<FoodDeliveryDbContext>();
    await db.Database.MigrateAsync();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
