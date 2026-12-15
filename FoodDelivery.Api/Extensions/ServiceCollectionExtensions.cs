using FoodDelivery.Api.Grpc;
using FoodDelivery.Api.Middleware;
using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Protos;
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

    /// <summary>
    /// Регистрирует gRPC-клиент и фоновый приёмник заказов, если в конфигурации включён режим <c>BusType = "gRPC"</c>.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Обновлённая коллекция сервисов DI.</returns>
    public static IServiceCollection AddGrpcReceiver(this IServiceCollection services, IConfiguration configuration)
    {
        var busType = configuration["BusType"];
        if (!string.Equals(busType, "gRPC", StringComparison.OrdinalIgnoreCase))
        {
            return services;
        }

        var generatorAddress = configuration["Grpc:GeneratorAddress"] ?? "http://fooddelivery-generator-grpc";

        services.AddGrpcClient<OrderGrpcService.OrderGrpcServiceClient>(options =>
            {
                options.Address = new Uri(generatorAddress);
            })
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.Timeout = Timeout.InfiniteTimeSpan;
            })
            .ConfigureAdditionalHttpMessageHandlers((handlers, _) =>
            {
                for (var i = handlers.Count - 1; i >= 0; i--)
                {
                    if (handlers[i].GetType().Name.Contains("Resilience", StringComparison.OrdinalIgnoreCase))
                    {
                        handlers.RemoveAt(i);
                    }
                }
            });

        services.AddHostedService<FoodDeliveryGrpcClient>();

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
