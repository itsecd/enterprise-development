using Bogus;
using DryCleaner.Application.Contracts.Order;
using DryCleaner.Shared.Enums;

namespace DryCleaner.Generator.Generator;

/// <summary>
/// Генератор контрактов заказов химчистки.
/// </summary>
public static class OrderGenerator
{
    /// <summary>
    /// Создает заданное количество заказов для указанных клиентов и изделий.
    /// </summary>
    /// <param name="count">Количество заказов.</param>
    /// <param name="clientIds">Идентификаторы существующих клиентов.</param>
    /// <param name="productIds">Идентификаторы существующих изделий.</param>
    /// <returns>Список сгенерированных заказов.</returns>
    public static List<OrderCreateUpdateDto> Generate(int count, int[] clientIds, int[] productIds)
    {
        return new Faker<OrderCreateUpdateDto>()
            .CustomInstantiator(faker => new OrderCreateUpdateDto(
                faker.PickRandom(clientIds),
                faker.PickRandom(productIds),
                faker.Date.Recent(30, DateTime.UtcNow).ToUniversalTime(),
                faker.Random.Int(1, 30),
                OrderStatus.Accepted))
            .Generate(count);
    }
}
