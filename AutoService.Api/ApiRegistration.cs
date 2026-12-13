using AutoService.Api.Controllers;
using AutoService.Api.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace AutoService.Api;

/// <summary>Регистрация HTTP API автосервиса.</summary>
public static class ApiRegistration
{
    /// <summary>Подключает контроллеры, OpenAPI и обработчик ошибок.</summary>
    public static void AddAutoServiceApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(OrdersController).Assembly);
        services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Title = "Автосервис";
            document.Info.Description = "REST API автосервиса, вариант 42.";
            return Task.CompletedTask;
        }));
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
            app.MapScalarApiReference();
        }

        app.MapHealthChecks("/health");
    }
}
