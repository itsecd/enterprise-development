using FoodDelivery.Application.Repositories;
using FoodDelivery.Infrastructure.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Методы расширения для регистрации EF Core инфраструктуры в DI-контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует <see cref="FoodDeliveryDbContext"/> и EF Core репозитории.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="connectionString">Строка подключения к SQL Server.</param>
    /// <returns>Коллекция сервисов DI.</returns>
    public static IServiceCollection AddEfCoreInfrastructure(
        this IServiceCollection services,
        string? connectionString)
    {
        services.AddDbContext<FoodDeliveryDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();

        return services;
    }
}
