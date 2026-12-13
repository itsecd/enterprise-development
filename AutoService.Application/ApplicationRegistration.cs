using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AutoService.Application;

/// <summary>Регистрация сервисов автосервиса.</summary>
public static class ApplicationRegistration
{
    /// <summary>Добавляет сервисы CRUD и аналитики.</summary>
    public static void AddAutoServiceApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ICarService, CarService>();
        services.AddScoped<IMechanicService, MechanicService>();
        services.AddScoped<IWorkTypeService, WorkTypeService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
    }
}
