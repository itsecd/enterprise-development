using Bogus;
using DryCleaner.Application.Contracts.DTOs.Order;
using DryCleaner.Shared.Enums;

namespace DryCleaner.Generator.Nats.Domain;

/// <summary>
/// Создаёт контракты заказов химчистки
/// </summary>
internal static class OrderGenerator
{
    /// <summary>
    /// Уникальные пары клиента и изделия
    /// </summary>
    private static readonly (int CustomerId, int ItemId)[] SeedPairs =
    [
        (1, 1),
        (2, 2),
        (3, 3),
        (1, 2),
        (4, 4),
        (5, 5),
        (6, 6),
        (1, 8),
        (7, 9),
        (8, 10),
        (9, 1),
        (2, 4),
        (10, 6),
        (1, 7),
        (4, 3)
    ];

    /// <summary>
    /// Генерирует одну партию заказов с датой приёма за последнюю неделю
    /// </summary>
    public static List<OrderCreateUpdateDto> Generate(int count)
    {
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        return new Faker<OrderCreateUpdateDto>()
            .WithRecord()
            .RuleFor(order => order.CustomerId,
                faker => faker.PickRandom(SeedPairs).CustomerId)
            .RuleFor(order => order.ItemId,
                (faker, order) => faker.PickRandom(
                    SeedPairs.Where(pair => pair.CustomerId == order.CustomerId)).ItemId)
            .RuleFor(order => order.AcceptanceDate,
                faker => DateOnly.FromDateTime(faker.Date.Between(now.AddDays(-7), now)))
            .RuleFor(order => order.CompletionDays,
                faker => faker.Random.Int(1, 10))
            .RuleFor(order => order.Status,
                (faker, order) => order.AcceptanceDate.AddDays(order.CompletionDays) > today
                    ? OrderStatus.InProgress
                    : faker.PickRandom(OrderStatus.Ready, OrderStatus.Issued))
            .Generate(count);
    }
}