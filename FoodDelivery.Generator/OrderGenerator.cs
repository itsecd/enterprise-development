using Bogus;
using FoodDelivery.Application.Contracts.DTOs;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator;

/// <summary>
/// Создаёт контракты заказов и их позиции с помощью Bogus
/// </summary>
/// <param name="options">Параметры генерации заказов</param>
public sealed class OrderGenerator(IOptions<OrderGeneratorOptions> options)
{
    private readonly OrderGeneratorOptions _options = options.Value;

    /// <summary>
    /// Создаёт партию заказов с позициями
    /// </summary>
    /// <param name="count">Количество заказов в партии</param>
    /// <returns>Список сгенерированных заказов</returns>
    public IReadOnlyList<GeneratedOrderDto> Generate(int count)
    {
        return new Faker<GeneratedOrderDto>()
            .CustomInstantiator(GenerateOrder)
            .Generate(count);
    }

    private GeneratedOrderDto GenerateOrder(Faker faker)
    {
        var createdAt = DateTime.SpecifyKind(
            faker.Date.Recent(7, DateTime.Now.AddHours(-1)),
            DateTimeKind.Unspecified);

        DateTime? deliveredAt = faker.Random.Bool()
            ? createdAt.AddMinutes(faker.Random.Int(20, 60))
            : null;

        var itemCount = faker.Random.Int(1, Math.Min(2, _options.DishIds.Length));

        var items = faker.PickRandom(_options.DishIds.AsEnumerable(), itemCount)
            .Select(dishId => new GeneratedOrderItemDto(
                dishId,
                faker.Random.Int(1, 4)))
            .ToArray();

        return new GeneratedOrderDto(
            faker.Random.Int(1, _options.MaxCustomerId),
            _options.RestaurantId,
            createdAt,
            deliveredAt,
            items);
    }
}