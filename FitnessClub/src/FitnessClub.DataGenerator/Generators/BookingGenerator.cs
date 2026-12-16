using Bogus;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;

namespace FitnessClub.DataGenerator.Generators;

public sealed class BookingGenerator
{

    private readonly Faker _faker = new();
    public EntityChangedEvent<BookingDto> Generate(
        IReadOnlyCollection<int> clientIds,
        IReadOnlyCollection<int> trainerIds,
        IReadOnlyCollection<int> hallIds)
    {
        if (clientIds.Count == 0 ||
            trainerIds.Count == 0 ||
            hallIds.Count == 0)
        {
            throw new InvalidOperationException(
                "Необходимо передать непустые коллекции идентификаторов клиентов, тренеров и залов");
        }
        var booking = new BookingDto(
            Id: _faker.Random.Int(1_000_000, int.MaxValue - 1),
            ClientId: _faker.PickRandom<int>(clientIds),
            TrainerId: _faker.PickRandom<int>(trainerIds),
            HallId: _faker.PickRandom<int>(hallIds),
            DateTime: DateTime.Today
                .AddDays(_faker.Random.Int(1, 30))
                .AddHours(_faker.Random.Int(8, 20))
                .AddMinutes(_faker.PickRandom(0, 15, 30, 45, 59)),
            IsTrial: _faker.Random.Bool(),
            Duration: TimeSpan.FromMinutes(
                _faker.PickRandom(30, 45, 60, 90, 120, 150)));
        return new(
            "BookingGenerated",
            booking.Id,
            booking,
            DateTime.UtcNow);
    }
}