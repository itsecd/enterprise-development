using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AutoService.Api;

/// <summary>Регистрация HTTP API автосервиса.</summary>
public static class ApiRegistration
{
    /// <summary>Подключает контроллеры, OpenAPI и обработчик ошибок.</summary>
    public static void AddAutoServiceApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(OrdersController).Assembly);
        services.AddOpenApi();
        services.AddProblemDetails();
        services.AddHealthChecks();
        services.AddExceptionHandler<ApiExceptionHandler>();
    }

    /// <summary>Настраивает логирование, обработку ошибок и маршруты HTTP.</summary>
    public static void MapAutoServiceApi(this WebApplication app)
    {
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseExceptionHandler();
        app.MapControllers();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapHealthChecks("/health");
    }
}
