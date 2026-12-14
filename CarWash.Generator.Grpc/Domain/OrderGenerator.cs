using Bogus;
using CarWash.Application.Contracts.Orders;

namespace CarWash.Generator.Grpc.Domain;

/// <summary>
/// Статический класс для генерации контрактов заказов
/// </summary>
internal static class OrderGenerator
{
    /// <summary>
    /// Совместимые пары идентификаторов автомобилей и процедур
    /// </summary>
    private static readonly (int CarId, int ProcedureId)[] SeedPairs =
    [
        (1, 1),
        (2, 2),
        (2, 3),
        (3, 1),
        (4, 2),
        (5, 10),
        (6, 10),
        (7, 1),
        (8, 8),
        (11, 5),
        (14, 8),
        (15, 2)
    ];

    /// <summary>
    /// Генерирует заданное количество контрактов заказов
    /// </summary>
    /// <param name="count">Количество генерируемых заказов</param>
    /// <returns>Коллекция контрактов заказов</returns>
    public static List<OrderCreateUpdateDto> Generate(int count)
    {
        var now = DateTime.Now;

        return new Faker<OrderCreateUpdateDto>()
            .WithRecord()
            .RuleFor(order => order.CarId,
                faker => faker.PickRandom(SeedPairs).CarId)
            .RuleFor(order => order.ProcedureId,
                (faker, order) => faker.PickRandom(
                    SeedPairs.Where(pair => pair.CarId == order.CarId)).ProcedureId)
            .RuleFor(order => order.StartTime,
                faker => faker.Date.Between(now, now.AddDays(7)))
            .RuleFor(order => order.WashBoxNumber,
                faker => faker.Random.Int(1, 4))
            .Generate(count);
    }
}