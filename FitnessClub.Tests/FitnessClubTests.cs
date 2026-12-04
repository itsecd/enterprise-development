using FitnessClub.Application.Services;
using FitnessClub.Domain.Entities;
using FitnessClub.Infrastructure.InMemory.Repositories;

namespace FitnessClub.Tests;

/// <summary>Проверки аналитических запросов фитнес-клуба.</summary>
/// <param name="fixture">Фикстура с исходными данными для запросов.</param>
public class FitnessClubTests(FitnessClubFixture fixture) : IClassFixture<FitnessClubFixture>
{
    /// <summary>
    /// Проверяет выборку клиентов с истёкшим абонементом с сортировкой по ФИО.
    /// </summary>
    [Fact]
    public void ShouldReturnClientsWithExpiredSubscriptionsOrderedByName()
    {
        string[] expectedNames =
        [
            "Андреев Алексей Сергеевич",
            "Беляева Мария Олеговна",
            "Васильев Дмитрий Игоревич",
            "Громова Елена Павловна",
            "Денисов Павел Андреевич"
        ];

        var today = DateOnly.FromDateTime(fixture.ReferenceTime);

        var actualNames = fixture.Data.Clients
            .Where(client => client.SubscriptionEndDate < today)
            .OrderBy(client => client.FullName)
            .Select(client => client.FullName)
            .ToArray();

        Assert.Equal(expectedNames, actualNames);
    }

    /// <summary>
    /// Проверяет доступность выбранного зала в текущий момент времени.
    /// </summary>
    /// <param name="startOffsetHours">Начало занятия в часах относительно текущего момента.</param>
    /// <param name="endOffsetHours">Окончание занятия в часах относительно текущего момента или null.</param>
    /// <param name="expectedAvailability">Ожидаемая доступность зала после добавления занятия.</param>
    [Theory]
    [InlineData(-2, null, false)]
    [InlineData(-2, 2, false)]
    [InlineData(-2, -1, true)]
    [InlineData(2, null, true)]
    public void ShouldDetermineGymAvailability(int startOffsetHours, int? endOffsetHours, bool expectedAvailability)
    {
        var store = new FitnessClubStore(fixture.Data);
        var gyms = new GymRepository(store);
        var sessions = new TrainingSessionRepository(store);
        var service = new GymService(gyms, sessions);
        var gym = gyms.Add(new Gym { Name = "Тестовый зал" });

        Assert.True(service.IsAvailable(gym.Id));

        var now = DateTime.Now;
        sessions.Add(new TrainingSession
        {
            Client = fixture.Data.Clients[0],
            Trainer = fixture.Data.Trainers[0],
            Gym = gym,
            StartsAt = now.AddHours(startOffsetHours),
            EndsAt = endOffsetHours.HasValue ? now.AddHours(endOffsetHours.Value) : null
        });

        Assert.Equal(expectedAvailability, service.IsAvailable(gym.Id));
    }

    /// <summary>
    /// Проверяет получение занятий текущего месяца для выбранного зала.
    /// </summary>
    [Fact]
    public void ShouldReturnCurrentMonthTrainingsForSelectedGym()
    {
        const int gymId = 1;

        int[] expectedSessionIds = [1, 2, 3];

        var actualSessionIds = fixture.Data.TrainingSessions
            .Where(session => session.Gym.Id == gymId &&
                session.StartsAt.Year == fixture.ReferenceTime.Year &&
                session.StartsAt.Month == fixture.ReferenceTime.Month)
            .Select(session => session.Id)
            .ToArray();

        Assert.Equal(expectedSessionIds, actualSessionIds);
    }

    /// <summary>
    /// Проверяет выборку тренеров со стажем не менее пяти лет.
    /// </summary>
    [Fact]
    public void ShouldReturnTrainersWithAtLeastFiveYearsExperience()
    {
        string[] expectedNames =
        [
            "Соколов Артём Викторович",
            "Крылова Наталья Сергеевна",
            "Попов Максим Ильич",
            "Лебедева Дарья Александровна",
            "Новиков Артур Валерьевич",
            "Павлова Светлана Юрьевна"
        ];

        var actualNames = fixture.Data.Trainers
            .Where(trainer => trainer.WorkExperience >= 5)
            .Select(trainer => trainer.FullName)
            .ToArray();

        Assert.Equal(expectedNames, actualNames);
    }

    /// <summary>
    /// Проверяет получение пяти тренеров с наибольшим количеством записей на занятия.
    /// </summary>
    [Fact]
    public void ShouldReturnFiveMostPopularTrainers()
    {
        int[] expectedTrainerIds = [11, 12, 13, 14, 15];

        var actualTrainerIds = fixture.Data.TrainingSessions
            .GroupBy(session => session.Trainer)
            .OrderByDescending(group => group.Count())
            .Take(5)
            .Select(group => group.Key.Id)
            .ToArray();

        Assert.Equal(expectedTrainerIds, actualTrainerIds);
    }
}
