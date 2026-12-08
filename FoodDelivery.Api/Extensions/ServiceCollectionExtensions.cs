using FoodDelivery.Api.Middleware;
using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using FoodDelivery.Infrastructure.EfCore.Repositories;
using Mapster;
using MapsterMapper;

namespace FoodDelivery.Api.Extensions;

/// <summary>
/// Методы расширения для регистрации зависимостей приложения FoodDelivery.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует EF Core-репозитории, конфигурацию Mapster, прикладные сервисы и обработку ошибок API.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <returns>Обновлённая коллекция сервисов DI.</returns>
    public static IServiceCollection AddFoodDeliveryServices(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddEfCoreRepositories();
        services.AddMapping();
        services.AddApplicationServices();

        return services;
    }

    private static void AddEfCoreRepositories(this IServiceCollection services)
    {
        services.AddScoped<IRepository<Category, int>, EfCategoryRepository>();
        services.AddScoped<IRepository<Client, int>, EfClientRepository>();
        services.AddScoped<IRepository<Restaurant, int>, EfRestaurantRepository>();
        services.AddScoped<IRepository<Dish, int>, EfDishRepository>();
        services.AddScoped<IOrderRepository, EfOrderRepository>();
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
