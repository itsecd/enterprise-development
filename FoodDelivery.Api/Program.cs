using System.Reflection;
using System.Text.Json.Serialization;
using FoodDelivery.Api.Grpc;
using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Contracts.Protos;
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
builder.Services.AddScoped<OrderEfCoreRepository>();
builder.Services.AddScoped<IRepository<Order, int>>(sp => sp.GetRequiredService<OrderEfCoreRepository>());
builder.Services.AddScoped<IOrderRepository>(sp => sp.GetRequiredService<OrderEfCoreRepository>());
builder.Services.AddScoped<IRepository<OrderItem, int>, OrderItemEfCoreRepository>();

builder.Services.AddScoped<IDishCategoryService, DishCategoryService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IApplicationService<DishDto, DishCreateUpdateDto, int>, DishService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICourierService, CourierService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IApplicationService<OrderItemDto, OrderItemCreateUpdateDto, int>, OrderItemService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var generatorScheme = !string.IsNullOrWhiteSpace(builder.Configuration["services:fooddelivery-generator:http:0"])
    ? "http"
    : "https";

builder.Services.AddGrpcClient<OrderGeneratorService.OrderGeneratorServiceClient>(options =>
{
    options.Address = new Uri($"{generatorScheme}://fooddelivery-generator");
});
builder.Services.AddHostedService<OrderGeneratorGrpcClient>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var clientOrigin = builder.Configuration["Client:Origin"];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (!string.IsNullOrWhiteSpace(clientOrigin))
        {
            policy.WithOrigins(clientOrigin)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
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

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
