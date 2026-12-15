using Bogus;
using DryCleaning.Contracts.Dto;

namespace DryCleaning.Generator;

/// <summary>Формирует заказы для клиентов и изделий из начальных данных химчистки.</summary>
public sealed class OrderGenerator
{
    private readonly Faker<OrderCreateDto> _faker = new Faker<OrderCreateDto>()
        .RuleFor(x => x.ClientId, f => f.Random.Int(1, 10))
        .RuleFor(x => x.ItemId, f => f.Random.Int(1, 10))
        .RuleFor(x => x.ProcessingDays, f => f.Random.Int(1, 14));

    /// <summary>Возвращает следующий заказ.</summary>
    public OrderCreateDto Next() => _faker.Generate();
}
