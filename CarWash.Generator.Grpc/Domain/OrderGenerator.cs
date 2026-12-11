using Bogus;
using CarWash.Application.Contracts.Orders;

namespace CarWash.Generator.Grpc.Domain;

internal static class OrderGenerator
{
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

    public static List<OrderCreateUpdateDto> Generate(int count)
    {
        var now = DateTime.Now;

        return new Faker<OrderCreateUpdateDto>()
            .CustomInstantiator(faker =>
            {
                var pair = SeedPairs[faker.Random.Int(0, SeedPairs.Length - 1)];

                return new OrderCreateUpdateDto(
                    pair.CarId,
                    pair.ProcedureId,
                    faker.Date.Between(now, now.AddDays(7)),
                    faker.Random.Int(1, 4));
            })
            .Generate(count);
    }
}