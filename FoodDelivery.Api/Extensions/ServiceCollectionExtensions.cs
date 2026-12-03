using FoodDelivery.Api.Middleware;
using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain;
using FoodDelivery.Infrastructure.InMemory.Data;
using FoodDelivery.Infrastructure.InMemory.Repositories;
using Mapster;
using MapsterMapper;

namespace FoodDelivery.Api.Extensions;

/// <summary>
/// Методы расширения для регистрации зависимостей приложения FoodDelivery.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует in-memory репозитории, конфигурацию Mapster, прикладные сервисы и обработку ошибок API.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <returns>Обновлённая коллекция сервисов DI.</returns>
    public static IServiceCollection AddFoodDeliveryServices(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddInMemoryRepositories();
        services.AddMapping();
        services.AddApplicationServices();

        return services;
    }

    private static void AddInMemoryRepositories(this IServiceCollection services)
    {
        services.AddSingleton<FoodDeliverySeedData>();
        services.AddSingleton<IRepository<Category, int>, CategoryRepository>();
        services.AddSingleton<IRepository<Client, int>, ClientRepository>();
        services.AddSingleton<IRepository<Restaurant, int>, RestaurantRepository>();
        services.AddSingleton<IRepository<Dish, int>, DishRepository>();
        services.AddSingleton<IOrderRepository, OrderRepository>();
    }

    private static void AddMapping(this IServiceCollection services)
    {
        var config = new TypeAdapterConfig();
        config.Scan(typeof(MappingRegister).Assembly);

        services.AddSingleton(config);
        services.AddScoped<IMapper, Mapper>();
    }

    private static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<IDishService, DishService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
    }
}
