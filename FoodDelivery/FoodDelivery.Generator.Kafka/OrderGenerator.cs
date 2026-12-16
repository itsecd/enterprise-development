using Bogus;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Kafka;

/// <summary>
/// Формирует контракты заказов по начальным данным MySQL
/// </summary>
internal static class OrderGenerator
{
    /// <summary>
    /// Генерирует заданное число заказов
    /// </summary>
    /// <param name="count">Количество заказов</param>
    /// <returns>Список контрактов заказов</returns>
    public static List<OrderRequest> GenerateOrders(int count)
    {
        return new Faker<OrderRequest>()
            .RuleFor(order => order.CustomerId, faker => faker.Random.Int(1, 10))
            .RuleFor(order => order.RestaurantId, faker => faker.Random.Int(1, 10))
            .RuleFor(order => order.CreatedAt, faker => faker.Date.Recent(7, DateTime.UtcNow))
            .Generate(count);
    }
}
