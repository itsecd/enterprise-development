using Bogus;
using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Generator.Generation;

/// <summary>
/// Генератор случайных контрактов заказов
/// </summary>
public static class OrderGenerator
{
    private static readonly Faker<CreateOrderDto> _faker =
        new Faker<CreateOrderDto>("ru")
            .CustomInstantiator(faker =>
            {
                var orderTime = DateTime.Now
                    .AddDays(-faker.Random.Int(0, 30))
                    .AddMinutes(-faker.Random.Int(0, 120));

                var deliveryTime = orderTime
                    .AddMinutes(faker.Random.Int(20, 90));

                return new CreateOrderDto(
                    CustomerId: faker.PickRandom(
                        SeedIds.Customers),

                    RestaurantId: faker.PickRandom(
                        SeedIds.Restaurants),

                    CourierId: faker.PickRandom(
                        SeedIds.Couriers),

                    DeliveryAddress: faker.Address
                        .StreetAddress(),

                    OrderTime: orderTime,

                    DeliveryTime: deliveryTime,

                    TotalAmount: decimal.Round(
                        faker.Random.Decimal(300m, 5000m),
                        2)
                );
            });

    /// <summary>
    /// Генерирует заданное количество заказов
    /// </summary>
    /// <param name="count">Количество заказов</param>
    /// <returns>Список контрактов заказов</returns>
    public static List<CreateOrderDto> Generate(int count)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(count);

        lock (_faker)
        {
            return _faker.Generate(count);
        }
    }
}