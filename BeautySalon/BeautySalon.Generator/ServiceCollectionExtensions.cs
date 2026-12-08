using BeautySalon.Generator.Application;
using BeautySalon.Generator.Infrastructure;
using BeautySalon.Generator.Options;
using BeautySalon.Generator.Presentation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace BeautySalon.Generator;

/// <summary>
/// Расширения для регистрации служб генератора
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует фоновую генерацию, контроллер, OpenAPI и отправителя сообщений
    /// </summary>
    /// <typeparam name="TProducer">Реализация IProducerService для конкретного брокера</typeparam>
    /// <param name="services">Коллекция служб</param>
    /// <returns>Коллекция служб</returns>
    public static IServiceCollection AddGeneratorServices<TProducer>(this IServiceCollection services)
        where TProducer : class, IProducerService
    {
        services.AddOptions<GeneratorOptions>()
            .BindConfiguration(GeneratorOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IProducerService, TProducer>();
        services.AddHostedService<AppointmentGeneratorService>();
        services.AddControllers().AddApplicationPart(typeof(GeneratorController).Assembly);
        services.AddOpenApi();

        return services;
    }

    /// <summary>
    /// Настраивает обработку запросов генератора
    /// </summary>
    /// <param name="app">Веб-приложение</param>
    /// <returns>Веб-приложение</returns>
    public static WebApplication UseGeneratorServices(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapControllers();
        return app;
    }
}
