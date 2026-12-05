using Bogus;
using FitnessClub.Contracts.Grpc;
using FitnessClub.Domain.Seeds;

namespace FitnessClub.Generator;

/// <summary>
/// Генерирует пакеты контрактов <see cref="BookingMessage"/> на Bogus,
/// ссылающихся на существующих сид-клиентов и сид-тренеров.
/// </summary>
public sealed class BookingGenerator
{
    private static readonly string[] Halls =
        ["Силовой зал", "Зал групповых занятий", "Зал единоборств", "Бассейн", "Кардио-зал"];

    private readonly Faker _faker;

    /// <summary>Создаёт генератор с указанным сидом (null — недетерминированно).</summary>
    public BookingGenerator(int? seed)
    {
        _faker = new Faker("ru");
        if (seed.HasValue)
            _faker.Random = new Randomizer(seed.Value);
    }

    /// <summary>Формирует один контракт записи на занятие.</summary>
    public BookingMessage Create(DateTime now)
    {
        var client = _faker.PickRandom(SeedIds.Clients);
        var trainer = _faker.PickRandom(SeedIds.Trainers);
        return new BookingMessage
        {
            Id = Guid.NewGuid().ToString(),
            ClientId = client.ToString(),
            TrainerId = trainer.ToString(),
            HallName = _faker.PickRandom(Halls),
            ScheduledAt = now.AddDays(_faker.Random.Int(1, 60))
                              .AddHours(_faker.Random.Int(7, 21)).ToString("O"),
            IsTrial = _faker.Random.Bool(0.2f)
        };
    }

    /// <summary>Формирует пакет из <paramref name="count"/> контрактов.</summary>
    public IReadOnlyList<BookingMessage> CreateBatch(int count, DateTime now)
    {
        var batch = new List<BookingMessage>(count);
        for (var i = 0; i < count; i++)
            batch.Add(Create(now));
        return batch;
    }
}
