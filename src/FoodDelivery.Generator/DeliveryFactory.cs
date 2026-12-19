using Bogus;
using FoodDelivery.Contracts;

namespace FoodDelivery.Generator;

internal static class DeliveryFactory
{
    private static readonly Faker Faker = new("ru");
    private static readonly (string Restaurant, string Category, string Dish)[] Menu =
    [
        ("Базилик", "Пицца", "Маргарита"),
        ("Лапша", "Супы", "Рамен с курицей"),
        ("Тёплый хлеб", "Выпечка", "Хачапури"),
        ("Корица", "Десерты", "Яблочный штрудель")
    ];

    public static GeneratedDelivery Create()
    {
        var menu = Faker.PickRandom(Menu);
        var price = Faker.Random.Int(200, 899);
        var quantity = Faker.Random.Int(1, 4);
        var delivered = DateTimeOffset.UtcNow;
        var created = delivered.AddMinutes(-Faker.Random.Int(15, 74));

        return new GeneratedDelivery(
            Guid.NewGuid(),
            new ClientCreateUpdateDto(Faker.Name.FullName(), Faker.Phone.PhoneNumber("+7900#######"), Faker.Address.StreetAddress()),
            new RestaurantCreateUpdateDto(menu.Restaurant, Faker.Address.StreetAddress(), Faker.Random.Int(35, 50) / 10.0, new(8, 0), new(23, 0)),
            new CategoryCreateUpdateDto(menu.Category),
            new DishCreateUpdateDto(menu.Dish, Faker.Random.Int(180, 500), price, 0, 0),
            new OrderCreateUpdateDto(0, 0, created, delivered, price * quantity),
            new OrderItemCreateUpdateDto(0, 0, quantity, price));
    }
}
