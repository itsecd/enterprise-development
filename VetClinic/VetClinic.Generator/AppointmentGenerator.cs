using System.Globalization;
using Bogus;
using Bogus.DataSets;
using VetClinic.Contracts.Messages;
using VetClinic.Shared;

namespace VetClinic.Generator;

/// <summary>
/// Генерирует записи на приём на основе начальных справочников клиники
/// </summary>
internal sealed class AppointmentGenerator
{
    private static readonly (AnimalSpecies Species, int BreedId, int SpecializationId,
        string[] Nicknames, double MinWeight, double MaxWeight)[] Animals =
    [
        (AnimalSpecies.Dog, 1, 1, ["Рекс", "Пальма", "Бим"], 24, 36),
        (AnimalSpecies.Cat, 4, 2, ["Тиша", "Муся", "Барсик"], 3, 7),
        (AnimalSpecies.Bird, 6, 3, ["Кеша", "Рио", "Чика"], 0.03, 0.05),
        (AnimalSpecies.Rabbit, 8, 4, ["Пушок", "Кнопка", "Ушастик"], 2.5, 4.5),
        (AnimalSpecies.Hamster, 10, 8, ["Хома", "Рыжик", "Пончик"], 0.1, 0.2)
    ];

    private static readonly string[] Rooms = ["101", "102", "205"];
    private readonly Faker _faker = new("ru") { Random = new Randomizer(6411) };

    /// <summary>
    /// Создать первичный приём на следующее свободное в расписании генератора время
    /// </summary>
    /// <param name="previous">Последний опубликованный контракт</param>
    public AppointmentContract? Generate(AppointmentContract? previous)
    {
        var today = DateTime.Today;
        var dateTime = today.AddDays(1).AddHours(9);
        var roomIndex = 0;
        if (previous is not null && previous.DateTime >= dateTime)
        {
            dateTime = previous.DateTime;
            roomIndex = Array.IndexOf(Rooms, previous.RoomNumber) + 1;
            if (roomIndex == Rooms.Length)
            {
                roomIndex = 0;
                dateTime = dateTime.Hour == 17 ? dateTime.Date.AddDays(1).AddHours(9) : dateTime.AddHours(1);
            }
        }

        if (dateTime.Date > today.AddDays(14))
        {
            return null;
        }

        var animal = _faker.PickRandom(Animals);
        var owner = new OwnerContract(
            GenerateFullName(_faker),
            $"{_faker.Address.StreetAddress()}, г. {_faker.Address.City()}",
            _faker.Phone.PhoneNumber("+79#########"));
        var pet = new PetContract(
            _faker.PickRandom(animal.Nicknames),
            animal.Species,
            animal.BreedId,
            _faker.Date.Between(today.AddYears(-2), today.AddMonths(-2)).Date,
            Math.Round(_faker.Random.Double(animal.MinWeight, animal.MaxWeight), 2));
        var age = _faker.Random.Int(25, 65);
        var passport = Random.Shared.NextInt64(10_000_000_000).ToString("D10", CultureInfo.InvariantCulture);
        var vet = new VetContract(
            passport.Insert(4, " "),
            GenerateFullName(_faker),
            today.Year - age,
            animal.SpecializationId,
            _faker.Random.Int(1, age - 24));

        return new AppointmentContract(Guid.NewGuid(), owner, pet, vet, dateTime, Rooms[roomIndex], IsRepeat: false);
    }

    /// <summary>
    /// Сгенерировать фамилию, имя и отчество
    /// </summary>
    /// <param name="faker">Генератор на русском языке</param>
    private static string GenerateFullName(Faker faker)
    {
        var gender = faker.Random.Enum<Name.Gender>();
        var patronymic = gender == Name.Gender.Male
            ? faker.PickRandom("Александрович", "Иванович", "Сергеевич")
            : faker.PickRandom("Александровна", "Ивановна", "Сергеевна");
        return $"{faker.Name.LastName(gender)} {faker.Name.FirstName(gender)} {patronymic}";
    }
}
