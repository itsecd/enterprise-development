using Bogus;
using FitnessGym.Contracts.Dto;
using FitnessGym.Contracts.Enums;
using FitnessGym.Contracts.Generation;

namespace FitnessGym.Generator;

/// <summary>
/// Генерирует согласованные контракты без доступа к API, доменным классам и базе данных.
/// </summary>
public sealed class ClubDataGenerator
{
    private readonly Faker _faker;
    private readonly HashSet<string> _passportNumbers = [];

    public ClubDataGenerator(int? seed = null)
    {
        _faker = new Faker("ru");
        if (seed is { } value)
        {
            _faker.Random = new Randomizer(value);
        }
    }

    public GeneratedDataBatch CreateBatch(int size, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, 100);
        var today = DateOnly.FromDateTime(now);
        var clients = new List<UpsertClientDto>();
        var trainers = new List<UpsertTrainerDto>();
        var specializations = new List<UpsertSpecializationDto>();
        var sessions = new List<UpsertTrainingSessionDto>();
        string[] activities = ["Йога", "Пилатес", "Бокс", "Фитнес", "Плавание", "Стретчинг"];
        for (var index = 0; index < size; index++)
        {
            specializations.Add(new UpsertSpecializationDto { Name = _faker.PickRandom(activities) });
            var clientGender = _faker.PickRandom<Gender>();
            clients.Add(new UpsertClientDto
            {
                PassportNumber = CreatePassportNumber(),
                FullName = CreateName(clientGender),
                Gender = clientGender,
                BirthDate = today.AddYears(-_faker.Random.Int(18, 70)).AddDays(-_faker.Random.Int(0, 364)),
                Phone = _faker.Phone.PhoneNumber("+7 (9##) ###-##-##"),
                SubscriptionStart = today.AddDays(-_faker.Random.Int(1, 30)),
                SubscriptionEnd = today.AddDays(_faker.Random.Int(31, 365)),
            });
            var trainerGender = _faker.PickRandom<Gender>();
            var age = _faker.Random.Int(23, 65);
            trainers.Add(new UpsertTrainerDto
            {
                PassportNumber = CreatePassportNumber(),
                FullName = CreateName(trainerGender),
                Gender = trainerGender,
                BirthDate = today.AddYears(-age).AddDays(-_faker.Random.Int(0, 364)),
                SpecializationId = index,
                ExperienceYears = _faker.Random.Int(1, age - 18),
            });
            for (var visit = 0; visit < 2; visit++)
            {
                var start = today.AddDays(_faker.Random.Int(1, 30))
                    .ToDateTime(new TimeOnly(_faker.Random.Int(8, 20), 0));
                sessions.Add(new UpsertTrainingSessionDto
                {
                    ClientId = index,
                    TrainerId = index,
                    StartsAt = start,
                    EndsAt = visit == 0 ? start.AddHours(1) : null,
                    HallName = $"Зал {_faker.Random.Int(1, 5)}",
                    IsTrial = visit == 0 && _faker.Random.Bool(),
                });
            }
        }

        return new GeneratedDataBatch
        {
            MessageId = Guid.NewGuid(),
            Specializations = specializations,
            Clients = clients,
            Trainers = trainers,
            Sessions = sessions,
        };
    }

    private string CreatePassportNumber()
    {
        string passport;
        do
        {
            passport = _faker.Random.ReplaceNumbers("#### ######");
        }
        while (!_passportNumbers.Add(passport));
        return passport;
    }

    private string CreateName(Gender gender)
    {
        var nameGender = gender == Gender.Male ? Bogus.DataSets.Name.Gender.Male : Bogus.DataSets.Name.Gender.Female;
        return $"{_faker.Name.LastName(nameGender)} {_faker.Name.FirstName(nameGender)}";
    }
}
