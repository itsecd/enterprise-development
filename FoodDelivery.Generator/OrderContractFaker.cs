using Bogus;
using FoodDelivery.Contracts.Grpc;
using FoodDelivery.Contracts.Orders;

namespace FoodDelivery.Generator;

/// <summary>
/// Генератор реалистичных контрактов заказов <see cref="OrderCreateUpdateDto"/> на базе библиотеки Bogus.
/// </summary>
public sealed class OrderContractFaker
{
    private readonly Faker _faker = new("ru");

    /// <summary>
    /// Генерирует новый контракт заказа <see cref="OrderCreateUpdateDto"/> на основе актуальных данных из БД.
    /// </summary>
    public OrderCreateUpdateDto Generate(
        IList<int> clientIds,
        IList<RestaurantDishesInfo> restaurants)
    {
        var clientId = _faker.PickRandom(clientIds);
        var restaurant = _faker.PickRandom(restaurants);

        var dishesCount = _faker.Random.Int(1, restaurant.DishIds.Count);
        var selectedDishes = _faker.Random.Shuffle(restaurant.DishIds)
            .Take(dishesCount)
            .ToList();

        var orderDateTime = DateTime.UtcNow.AddMinutes(-_faker.Random.Int(30, 180));
        DateTime? deliveryDateTime = _faker.Random.Bool(0.8f)
            ? orderDateTime.AddMinutes(_faker.Random.Int(20, 65))
            : null;

        return new OrderCreateUpdateDto(
            ClientId: clientId,
            RestaurantId: restaurant.RestaurantId,
            OrderDateTime: orderDateTime,
            DeliveryDateTime: deliveryDateTime,
            DishIds: selectedDishes);
    }
}