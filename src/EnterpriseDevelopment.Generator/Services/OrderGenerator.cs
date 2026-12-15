using System.Runtime.CompilerServices;
using Bogus;
using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using EnterpriseDevelopment.Generator.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseDevelopment.Generator.Services;

/// <summary>
/// Генерирует заказы по переданному каталогу
/// </summary>
/// <param name="options">Настройки генерации заказов</param>
public class OrderGenerator(IOptions<OrderGenerationOptions> options)
{
    /// <summary>
    /// Асинхронно генерирует пакеты заказов с задержкой между пакетами
    /// </summary>
    /// <param name="clients">Доступные клиенты</param>
    /// <param name="restaurants">Доступные рестораны</param>
    /// <param name="dishes">Доступные блюда</param>
    /// <param name="cancellationToken">Токен отмены генерации</param>
    /// <returns>Пакеты заказов или пустая последовательность при недостатке исходных данных</returns>
    public async IAsyncEnumerable<IReadOnlyList<CreateOrderDto>> GenerateBatchesAsync(
        IReadOnlyCollection<ClientDto> clients,
        IReadOnlyCollection<RestaurantDto> restaurants,
        IReadOnlyCollection<DishDto> dishes,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var clientIds = clients.Select(client => client.Id).Distinct().ToArray();
        var restaurantIds = restaurants.Select(restaurant => restaurant.Id).ToHashSet();
        var menus = dishes
            .Where(dish => restaurantIds.Contains(dish.RestaurantId))
            .GroupBy(dish => dish.RestaurantId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(dish => dish.Id).Distinct().ToArray());

        if (clientIds.Length == 0 || menus.Count == 0)
        {
            yield break;
        }

        var eligibleRestaurantIds = menus.Keys.ToArray();
        var settings = options.Value;
        var faker = new Faker();

        for (var batchIndex = 0; batchIndex < settings.BatchCount; batchIndex++)
        {
            var batch = new List<CreateOrderDto>(settings.BatchSize);

            for (var orderIndex = 0; orderIndex < settings.BatchSize; orderIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var restaurantId = faker.PickRandom(eligibleRestaurantIds);
                var menu = menus[restaurantId];
                var dishCount = faker.Random.Int(1, Math.Min(settings.MaxDishesPerOrder, menu.Length));
                var dishIds = faker.PickRandom(menu, dishCount).ToList();
                var deliveryMinutes = faker.Random.Int(settings.MinDeliveryMinutes, settings.MaxDeliveryMinutes);
                var deliveredAt = DateTimeOffset.UtcNow;

                batch.Add(new CreateOrderDto(
                    faker.PickRandom(clientIds),
                    restaurantId,
                    dishIds,
                    deliveredAt.AddMinutes(-deliveryMinutes),
                    deliveredAt));
            }

            yield return batch;

            if (batchIndex < settings.BatchCount - 1)
            {
                await Task.Delay(settings.DelayMilliseconds, cancellationToken);
            }
        }
    }
}
