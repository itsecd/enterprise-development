using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Api.Options;
using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using Microsoft.Extensions.Options;
using Npgsql;

namespace EnterpriseDevelopment.Api.BackgroundServices;

/// <summary>
/// Периодически публикует текущий каталог для генератора заказов
/// </summary>
/// <param name="producer">Клиент Kafka, управляемый контейнером зависимостей</param>
/// <param name="scopeFactory">Фабрика областей для чтения каталога</param>
/// <param name="options">Настройки публикации каталога</param>
/// <param name="logger">Журнал публикации каталога</param>
public class CatalogPublisher(
    IProducer<Null, string> producer,
    IServiceScopeFactory scopeFactory,
    IOptions<CatalogPublicationOptions> options,
    ILogger<CatalogPublisher> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(settings.IntervalMilliseconds));

        try
        {
            do
            {
                try
                {
                    var catalog = await ReadCatalogAsync(stoppingToken);
                    await producer.ProduceAsync(settings.Topic,
                        new Message<Null, string> { Value = JsonSerializer.Serialize(catalog) }, stoppingToken);
                    logger.LogInformation("Каталог опубликован в Kafka, клиентов {Clients}, ресторанов {Restaurants}, блюд {Dishes}",
                        catalog.Clients.Count, catalog.Restaurants.Count, catalog.Dishes.Count);
                }
                catch (Exception exception) when (exception is KafkaException { Error.IsFatal: false } ||
                    (exception.InnerException ?? exception) is NpgsqlException { IsTransient: true } or TimeoutException)
                {
                    logger.LogWarning(exception, "Публикация каталога будет повторена по расписанию");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Штатная остановка фоновой службы.
        }
    }

    private async Task<GenerationCatalogDto> ReadCatalogAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        return new GenerationCatalogDto(
            await services.GetRequiredService<IClientService>().GetAllAsync(cancellationToken),
            await services.GetRequiredService<IRestaurantService>().GetAllAsync(cancellationToken),
            await services.GetRequiredService<IDishService>().GetAllAsync(cancellationToken));
    }
}
