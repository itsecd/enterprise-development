using System.Net.Http.Json;
using AutoService.Contracts;
using AutoService.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);
using var host = builder.Build();
var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("AutoService.Generator");
var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();

await host.StartAsync();
try
{
    if (!Uri.TryCreate(builder.Configuration["Generator:ApiUrl"], UriKind.Absolute, out var apiUrl)
        || apiUrl.Scheme is not ("http" or "https"))
    {
        throw new InvalidOperationException("Generator:ApiUrl должен быть HTTP или HTTPS адресом API.");
    }

    var count = builder.Configuration.GetValue("Generator:OrderCount", 5);
    if (count is < 1 or > 1000)
    {
        throw new InvalidOperationException("Generator:OrderCount должен быть от 1 до 1000.");
    }

    var broker = builder.Configuration.GetConnectionString("rabbitmq")
        ?? throw new InvalidOperationException("ConnectionStrings:rabbitmq is required.");

    using var client = new HttpClient { BaseAddress = apiUrl, Timeout = TimeSpan.FromSeconds(15) };
    var token = lifetime.ApplicationStopping;
    var cars = await client.GetFromJsonAsync<CarResponse[]>("/api/cars", token) ?? [];
    var mechanics = await client.GetFromJsonAsync<MechanicResponse[]>("/api/mechanics", token) ?? [];
    var workTypes = await client.GetFromJsonAsync<WorkTypeResponse[]>("/api/work-types", token) ?? [];
    var orders = new OrderFactory(cars, mechanics, workTypes, DateTimeOffset.UtcNow).CreateBatch(count);

    var publisher = new OrderPublisher(new ConnectionFactory
    {
        Uri = new Uri(broker),
        AutomaticRecoveryEnabled = false,
        RequestedConnectionTimeout = TimeSpan.FromSeconds(5)
    }, logger);
    await publisher.PublishAsync(orders, token);
    logger.LogInformation("RabbitMQ подтвердил публикацию {Count} заказов.", orders.Count);

    return 0;
}
catch (Exception error)
{
    logger.LogError(error, "Генерация или отправка заказов завершилась ошибкой.");

    return 1;
}
finally
{
    await host.StopAsync();
}
