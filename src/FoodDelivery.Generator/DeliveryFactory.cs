using FoodDelivery.Contracts;

namespace FoodDelivery.Generator;

internal static class DeliveryFactory
{
    private static readonly string[] Clients = ["Анна Смирнова", "Иван Орлов", "Вера Соколова", "Денис Котов"];
    private static readonly string[] Streets = ["Лесная", "Садовая", "Полевая", "Молодёжная"];
    private static readonly (string Restaurant, string Category, string Dish)[] Menu =
    [
        ("Базилик", "Пицца", "Маргарита"),
        ("Лапша", "Супы", "Рамен с курицей"),
        ("Тёплый хлеб", "Выпечка", "Хачапури"),
        ("Корица", "Десерты", "Яблочный штрудель")
    ];

    public static GeneratedDelivery Create()
    {
        var random = Random.Shared;
        string Address() => $"ул. {Streets[random.Next(Streets.Length)]}, д. {random.Next(1, 150)}";

        var menu = Menu[random.Next(Menu.Length)];
        var price = random.Next(200, 900);
        var quantity = random.Next(1, 5);
        var delivered = DateTimeOffset.UtcNow;
        var created = delivered.AddMinutes(-random.Next(15, 75));

        return new GeneratedDelivery(
            Guid.NewGuid(),
            new ClientDto(0, Clients[random.Next(Clients.Length)], $"+7900{random.Next(10000000):D7}", Address()),
            new RestaurantDto(0, menu.Restaurant, Address(), random.Next(35, 51) / 10.0, new(8, 0), new(23, 0)),
            new CategoryDto(0, menu.Category),
            new DishDto(0, menu.Dish, random.Next(180, 501), price, 0, 0),
            new OrderDto(0, 0, 0, created, delivered, price * quantity),
            new OrderItemDto(0, 0, 0, quantity, price));
    }
}
