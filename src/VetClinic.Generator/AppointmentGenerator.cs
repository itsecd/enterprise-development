using Bogus;
using VetClinic.Contracts.Messages;
using VetClinic.Domain.Enums;

namespace VetClinic.Generator;

/// <summary>
/// Генерирует контракты записи на приём с согласованными породой и специализацией
/// </summary>
public sealed class AppointmentGenerator
{
    private sealed record AnimalTemplate(
        AnimalSpecies Species,
        int BreedId,
        int SpecializationId,
        string[] Nicknames,
        double MinWeight,
        double MaxWeight);

    private static readonly AnimalTemplate[] _animals =
    [
        new(AnimalSpecies.Cat, 1, 1, ["Мурка", "Барсик", "Тиша", "Муся"], 2.5, 8),
        new(AnimalSpecies.Dog, 4, 3, ["Рекс", "Пальма", "Бим", "Найда"], 12, 40),
        new(AnimalSpecies.Rodent, 7, 7, ["Хома", "Рыжик", "Пончик"], 0.05, 0.3),
        new(AnimalSpecies.Rabbit, 9, 8, ["Пушок", "Кнопка", "Ушастик"], 1.5, 4.5),
        new(AnimalSpecies.Bird, 10, 9, ["Кеша", "Рио", "Чика"], 0.03, 0.12),
        new(AnimalSpecies.Reptile, 12, 10, ["Тортилла", "Спайк", "Яша"], 0.3, 2.5),
        new(AnimalSpecies.Ferret, 14, 13, ["Фред", "Соня", "Шустрик"], 0.7, 2.2),
    ];

    private static readonly string[] _rooms = ["101", "102", "201", "202"];

    private readonly Faker _faker;

    public AppointmentGenerator()
        : this(Random.Shared.Next())
    {
    }

    public AppointmentGenerator(int seed)
    {
        _faker = new Faker("ru") { Random = new Randomizer(seed) };
    }

    /// <summary>
    /// Сгенерировать один контракт
    /// </summary>
    public AppointmentContract Generate()
    {
        var animal = _faker.PickRandom(_animals);
        var owner = new OwnerContract(
            _faker.Name.FullName(),
            _faker.Phone.PhoneNumber("+7 9## ###-##-##"),
            $"{_faker.Address.StreetAddress()}, г. {_faker.Address.City()}");

        var pet = new PetContract(
            _faker.PickRandom(animal.Nicknames),
            animal.Species,
            animal.BreedId,
            DateOnly.FromDateTime(_faker.Date.Between(DateTime.Today.AddYears(-8), DateTime.Today.AddMonths(-2))),
            Math.Round(_faker.Random.Double(animal.MinWeight, animal.MaxWeight), 2));

        var age = _faker.Random.Int(25, 65);
        var experience = _faker.Random.Int(1, Math.Max(1, age - 24));
        var veterinarian = new VeterinarianContract(
            $"45 {Random.Shared.Next(10_000_000, 99_999_999)}",
            _faker.Name.FullName(),
            animal.SpecializationId,
            DateTime.Today.Year - age,
            experience);

        var visitDateTime = DateTime.Today
            .AddDays(_faker.Random.Int(1, 14))
            .AddHours(_faker.Random.Int(9, 18))
            .AddMinutes(_faker.Random.Int(0, 3) * 15);

        return new AppointmentContract(
            Guid.NewGuid(),
            owner,
            pet,
            veterinarian,
            visitDateTime,
            _faker.PickRandom(_rooms),
            _faker.Random.Bool(0.3f));
    }
}
