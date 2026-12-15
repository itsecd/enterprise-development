using Bogus;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Domain;

/// <summary>
/// Генератор синтетических заказов на базе Bogus с намеренным включением части невалидных данных
/// для проверки серверной валидации.
/// </summary>
public class OrderGenerator
{
    private readonly Faker<OrderItemCreateUpdateDto> _itemFaker;
    private readonly Faker<OrderCreateUpdateDto> _orderFaker;

    /// <summary>
    /// Инициализирует генератор заказов и позиций заказа.
    /// </summary>
    public OrderGenerator()
    {
        _itemFaker = new Faker<OrderItemCreateUpdateDto>()
            .RuleFor(item => item.DishId, faker => faker.Random.Int(1, 17))
            .RuleFor(item => item.Quantity, faker => faker.Random.Bool(0.9f) ? faker.Random.Int(1, 5) : 0);

        _orderFaker = new Faker<OrderCreateUpdateDto>()
            .RuleFor(order => order.ClientId, faker => faker.Random.Int(1, 12))
            .RuleFor(order => order.RestaurantId, faker => faker.Random.Int(1, 12))
            .RuleFor(order => order.CookedAt, faker => faker.Date.Recent(14).ToUniversalTime())
            .RuleFor(order => order.DeliveredAt, (faker, order) =>
            {
                if (faker.Random.Bool(0.15f))
                {
                    return null;
                }

                return faker.Random.Bool(0.1f)
                    ? order.CookedAt.AddMinutes(-faker.Random.Int(5, 30))
                    : order.CookedAt.AddMinutes(faker.Random.Int(15, 75));
            })
            .RuleFor(order => order.Items, faker => _itemFaker.Generate(faker.Random.Int(1, 3)));
    }

    /// <summary>
    /// Генерирует пакет заказов заданного размера.
    /// </summary>
    /// <param name="count">Количество генерируемых заказов.</param>
    /// <returns>Список сгенерированных DTO заказов.</returns>
    public List<OrderCreateUpdateDto> GenerateBatch(int count)
    {
        return _orderFaker.Generate(count);
    }
}
