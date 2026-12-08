using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Api.BackgroundServices;
using EnterpriseDevelopment.Api.Options;
using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OptionsFactory = Microsoft.Extensions.Options.Options;

namespace EnterpriseDevelopment.Api.Tests;

public class CatalogPublisherTests
{
    [Fact]
    public async Task ExecuteAsync_PublishesFreshSnapshotsFromScopedServices()
    {
        var token = TestContext.Current.CancellationToken;
        var clients = Substitute.For<IClientService>();
        clients.GetAllAsync(Arg.Any<CancellationToken>()).Returns(
            new List<ClientDto> { new(1, "Первый клиент", "", "") },
            new List<ClientDto> { new(2, "Второй клиент", "", "") });
        var restaurants = Substitute.For<IRestaurantService>();
        restaurants.GetAllAsync(Arg.Any<CancellationToken>()).Returns(
            new List<RestaurantDto> { new(7, "Ресторан", "", 0, default, default) });
        var dishes = Substitute.For<IDishService>();
        dishes.GetAllAsync(Arg.Any<CancellationToken>()).Returns(
            new List<DishDto> { new(21, "Блюдо", 200, 300, 1, 7) });
        await using var services = new ServiceCollection()
            .AddScoped<IClientService>(_ => clients)
            .AddScoped<IRestaurantService>(_ => restaurants)
            .AddScoped<IDishService>(_ => dishes)
            .BuildServiceProvider(validateScopes: true);

        const string topic = "generation-catalog";
        var snapshots = new List<GenerationCatalogDto>();
        var twoSnapshots = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var producer = Substitute.For<IProducer<Null, string>>();
        producer.ProduceAsync(topic, Arg.Any<Message<Null, string>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                snapshots.Add(JsonSerializer.Deserialize<GenerationCatalogDto>(call.Arg<Message<Null, string>>().Value)!);
                if (snapshots.Count == 2)
                {
                    twoSnapshots.SetResult();
                }

                return new DeliveryResult<Null, string> { Topic = topic };
            });

        using var worker = new CatalogPublisher(producer, services.GetRequiredService<IServiceScopeFactory>(),
            OptionsFactory.Create(new CatalogPublicationOptions { Topic = topic, IntervalMilliseconds = 10 }),
            NullLogger<CatalogPublisher>.Instance);
        await worker.StartAsync(token);
        try
        {
            await twoSnapshots.Task.WaitAsync(TimeSpan.FromSeconds(5), token);
        }
        finally
        {
            await worker.StopAsync(token);
        }

        Assert.Equal(1, Assert.Single(snapshots[0].Clients).Id);
        Assert.Equal(2, Assert.Single(snapshots[1].Clients).Id);
        Assert.Equal(7, Assert.Single(snapshots[1].Restaurants).Id);
        Assert.Equal(21, Assert.Single(snapshots[1].Dishes).Id);
    }
}
