using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AutoService.Persistence;

/// <summary>Регистрация хранилища автосервиса и применение миграций.</summary>
public static class PersistenceRegistration
{
    /// <summary>Подключает контекст EF Core к базе автосервиса.</summary>
    public static void AddAutoServiceDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddSqlServerDbContext<AutoServiceDbContext>("autoservice");
    }

    /// <summary>Подключает SQL Server и регистрирует репозитории одной области запроса.</summary>
    public static void AddAutoServicePersistence(this IHostApplicationBuilder builder)
    {
        builder.AddAutoServiceDatabase();
        builder.Services.AddScoped<IClientRepository, ClientRepository>();
        builder.Services.AddScoped<ICarRepository, CarRepository>();
        builder.Services.AddScoped<IMechanicRepository, MechanicRepository>();
        builder.Services.AddScoped<IWorkTypeRepository, WorkTypeRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IOrderImportReceiptRepository, OrderImportReceiptRepository>();
        builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
        builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
    }

    /// <summary>Применяет миграции до начала обработки запросов.</summary>
    public static async Task MigrateAutoServiceAsync(this IHost host, CancellationToken cancellationToken)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AutoServiceDbContext>();

        await db.Database.MigrateAsync(cancellationToken);
    }
}
