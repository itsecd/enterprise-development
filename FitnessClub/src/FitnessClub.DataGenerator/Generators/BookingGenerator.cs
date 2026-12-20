using Bogus;
using FitnessClub.Contracts.Dtos.Edit;

namespace FitnessClub.DataGenerator.Generators;

public sealed class BookingGenerator
{
    private readonly Faker _faker = new();

    public BookingEditDto Generate(
        IReadOnlyCollection<int> clientIds,
        IReadOnlyCollection<int> trainerIds,
        IReadOnlyCollection<int> hallIds)
    {
        return new BookingEditDto
        {
            ClientId = _faker.PickRandom<int>(clientIds),
            TrainerId = _faker.PickRandom<int>(trainerIds),
            HallId = _faker.PickRandom<int>(hallIds),
            DateTime = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified)
                .AddDays(_faker.Random.Int(1, 30))
                .AddHours(_faker.Random.Int(8, 20))
                .AddMinutes(_faker.PickRandom(0, 15, 30, 45)),
            IsTrial = _faker.Random.Bool(),
            Duration = TimeSpan.FromMinutes(
                _faker.PickRandom(30, 45, 60, 90, 120, 150))
        };
    }
}
