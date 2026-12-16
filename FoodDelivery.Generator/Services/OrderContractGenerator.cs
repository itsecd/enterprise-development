using Bogus;
using FoodDelivery.Application.Contracts.Protos;
using Google.Protobuf.WellKnownTypes;

namespace FoodDelivery.Generator.Services;

/// <summary>
/// Генератор контрактов заказов на доставку еды с использованием библиотеки Bogus
/// </summary>
public class OrderContractGenerator
{
    private sealed record MenuDish(int DishId, double Price);

    private sealed record RestaurantMenu(int RestaurantId, MenuDish[] Dishes);

    private static readonly RestaurantMenu[] _menus =
    [
        new(1, [new(1, 450), new(2, 550), new(3, 420)]),
        new(2, [new(4, 890), new(5, 320), new(6, 180)]),
        new(3, [new(7, 350), new(8, 470), new(9, 150)]),
        new(4, [new(10, 320)])
    ];

    private readonly Faker<OrderContractMessage> _orderFaker = new Faker<OrderContractMessage>("ru")
        .Rules((faker, order) =>
        {
            var menu = faker.PickRandom(_menus);
            var status = faker.Random.Int(0, 4);
            var createdAt = DateTime.SpecifyKind(faker.Date.Recent(30), DateTimeKind.Utc);

            order.CustomerId = faker.Random.Int(1, 10);
            order.RestaurantId = menu.RestaurantId;
            order.CreatedAt = Timestamp.FromDateTime(createdAt);
            order.DeliveryAddress = $"{faker.Address.StreetName()}, д. {faker.Random.Int(1, 120)}";
            order.Status = status;
            order.PaymentMethod = faker.Random.Int(0, 2);
            order.DeliveryFee = faker.Random.Int(8, 25) * 10;

            if (status == 3)
            {
                order.CourierId = faker.Random.Int(1, 10);
                order.DeliveredAt = Timestamp.FromDateTime(createdAt.AddMinutes(faker.Random.Int(20, 75)));
            }
            else if (status == 2 || (status == 1 && faker.Random.Bool()))
            {
                order.CourierId = faker.Random.Int(1, 10);
            }

            var itemCount = faker.Random.Int(1, menu.Dishes.Length);
            foreach (var dish in faker.PickRandom(menu.Dishes, itemCount))
            {
                order.Items.Add(new OrderItemContractMessage
                {
                    DishId = dish.DishId,
                    Quantity = faker.Random.Int(1, 3),
                    UnitPrice = dish.Price
                });
            }
        });

    /// <summary>
    /// Сгенерировать партию контрактов заказов заданного размера
    /// </summary>
    public IList<OrderContractMessage> GenerateBatch(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Размер партии должен быть положительным");
        }

        return _orderFaker.Generate(count);
    }
}
