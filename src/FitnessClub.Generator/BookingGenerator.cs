using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Domain.Seeds;

namespace FitnessClub.Generator;

/// <summary>
/// Генерирует пакеты контрактов <see cref="BookingImportDto"/> на Bogus,
/// ссылающихся на существующих сид-клиентов и сид-тренеров.
/// </summary>
public sealed class BookingGenerator
{
    private static readonly string[] _halls =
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
    public BookingImportDto Create(DateTime now)
    {
        // ToArray() обязателен: Bogus.PickRandom имеет перегрузки для IEnumerable<T> и params T[],
        // и для IReadOnlyList<Guid> компилятор выбирает params с T=IReadOnlyList<Guid>,
        // возвращая сам список. Явный массив Guid[] выбирает нужную перегрузку.
        var client = _faker.PickRandom(SeedIds.Clients.ToArray());
        var trainer = _faker.PickRandom(SeedIds.Trainers.ToArray());
        return new BookingImportDto(
            Id: Guid.NewGuid(),
            ClientId: client,
            TrainerId: trainer,
            HallName: _faker.PickRandom(_halls),
            ScheduledAt: now.AddDays(_faker.Random.Int(1, 60))
                          .AddHours(_faker.Random.Int(7, 21)),
            IsTrial: _faker.Random.Bool(0.2f));
    }

    /// <summary>Формирует пакет из <paramref name="count"/> контрактов.</summary>
    public IReadOnlyList<BookingImportDto> CreateBatch(int count, DateTime now)
    {
        var batch = new List<BookingImportDto>(count);
        for (var i = 0; i < count; i++)
            batch.Add(Create(now));
        return batch;
    }
}
