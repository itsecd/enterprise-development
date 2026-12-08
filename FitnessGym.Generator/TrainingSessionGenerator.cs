using Bogus;
using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Import;

namespace FitnessGym.Generator;

/// <summary>
/// Генератор записей клиентов на персональные занятия
/// </summary>
public sealed class TrainingSessionGenerator
{
    private const int MinimumDurationMinutes = 45;
    private const int MaximumDurationMinutes = 90;
    private const double TrialVisitProbability = 0.15;

    private readonly Faker _faker = new("ru");

    /// <summary>
    /// Формирует набор записей на занятия текущего месяца
    /// </summary>
    /// <param name="references">Справочные данные для ссылок</param>
    /// <param name="count">Количество записей</param>
    /// <returns>Сгенерированные контракты записей.</returns>
    public IReadOnlyList<TrainingSessionEditDto> Generate(TrainingReferences references, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        if (references.ClientIds.Count == 0 ||
            references.TrainerIds.Count == 0 ||
            references.Halls.Count == 0)
        {
            throw new ArgumentException("Справочные данные для генерации не заполнены", nameof(references));
        }

        var firstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var daysInMonth = DateTime.DaysInMonth(firstDay.Year, firstDay.Month);

        var clients = references.ClientIds.ToArray();
        var trainers = references.TrainerIds.ToArray();
        var halls = references.Halls.ToArray();

        return Enumerable
            .Range(0, count)
            .Select(_ => CreateSession(clients, trainers, halls, firstDay, daysInMonth))
            .ToList();
    }

    private TrainingSessionEditDto CreateSession(
        int[] clients,
        int[] trainers,
        string[] halls,
        DateTime firstDay,
        int daysInMonth)
    {
        var day = _faker.Random.Int(1, daysInMonth);
        var hour = _faker.Random.Int(8, 20);
        var minute = _faker.PickRandom(0, 30);

        var startsTraining = new DateTime(firstDay.Year, firstDay.Month, day, hour, minute, 0);

        var duration = _faker.Random.Int(MinimumDurationMinutes, MaximumDurationMinutes);

        return new TrainingSessionEditDto(
            _faker.PickRandom(clients),
            _faker.PickRandom(trainers),
            startsTraining,
            startsTraining.AddMinutes(duration),
            _faker.PickRandom(halls),
            _faker.Random.Bool((float)TrialVisitProbability));
    }
}
