using DryCleaning.Application.Services;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Infrastructure.EfCore;

namespace DryCleaning.Api.Extensions;

/// <summary>
/// Регистрация сервисов приложения и репозиториев в контейнере зависимостей
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует репозитории на Entity Framework Core с базой данных MySQL.
    /// Строка подключения cleaning-db обязательна: при её отсутствии
    /// выполняется ошибка с понятным сообщением, неявный выбор хранилища исключён
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <param name="configuration">Конфигурация приложения</param>
    public static void AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("cleaning-db");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не задана строка подключения к MySQL (ConnectionStrings:cleaning-db). "
                + "Запустите сервер под оркестратором Aspire или задайте переменную окружения "
                + "ConnectionStrings__cleaning-db.");
        }

        services.AddEfCoreInfrastructure(connectionString);
    }

    /// <summary>
    /// Регистрирует отдельные сервисы для категорий, клиентов, изделий и заказов
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}