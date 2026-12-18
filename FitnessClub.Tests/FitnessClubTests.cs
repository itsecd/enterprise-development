using FitnessClub.Application.Services;
using FitnessClub.Domain;
using FitnessClub.Domain.Entities;
using FitnessClub.Infrastructure.InMemory.Repositories;

namespace FitnessClub.Tests;

/// <summary>
/// Проверки аналитических запросов фитнес-клуба.
/// </summary>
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
    /// <returns>Задача выполнения теста.</returns>
    [Theory]
    [InlineData(-2, null, true)]
    [InlineData(0, null, false)]
    [InlineData(-1, null, true)]
    [InlineData(-1, 0, true)]
    [InlineData(-2, 2, false)]
    [InlineData(-2, -1, true)]
    [InlineData(2, null, true)]
    public async Task ShouldDetermineGymAvailability(
        int startOffsetHours,
        int? endOffsetHours,
        bool expectedAvailability)
    {
        var store = new FitnessClubStore(fixture.Data);
        var gyms = new GymRepository(store);
        var sessions = new TrainingSessionRepository(store);
        var service = new GymService(gyms, sessions, new FixedClock(fixture.ReferenceTime));
        var cancellationToken = TestContext.Current.CancellationToken;
        var gym = await gyms.AddAsync(new Gym { Name = "Тестовый зал" }, cancellationToken);

        Assert.True(await service.IsAvailableAsync(gym.Id, cancellationToken));

        var now = fixture.ReferenceTime;
        await sessions.AddAsync(new TrainingSession
        {
            Client = fixture.Data.Clients[0],
            Trainer = fixture.Data.Trainers[0],
            Gym = gym,
            StartsAt = now.AddHours(startOffsetHours),
            EndsAt = endOffsetHours.HasValue ? now.AddHours(endOffsetHours.Value) : null
        }, cancellationToken);

        Assert.Equal(expectedAvailability, await service.IsAvailableAsync(gym.Id, cancellationToken));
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
    /// <returns>Задача выполнения теста.</returns>
    [Fact]
    public async Task ShouldReturnFiveMostPopularTrainers()
    {
        var store = new FitnessClubStore(fixture.Data);
        var service = new TrainerService(new TrainerRepository(store),
            new SpecializationRepository(store), new FixedClock(fixture.ReferenceTime));

        var trainers = await service.GetTopFiveAsync(TestContext.Current.CancellationToken);

        Assert.Equal([(11, 6), (12, 5), (13, 4), (14, 3), (15, 2)],
            trainers.Select(item => (item.Trainer.Id, item.TrainingCount)));
    }

    /// <summary>
    /// Проверяет выборку за сентябрь, когда по UTC ещё август.
    /// </summary>
    /// <returns>Задача выполнения теста.</returns>
    [Fact]
    public async Task ShouldUseClubMonthWhenUtcIsStillInAugust()
    {
        var store = new FitnessClubStore(fixture.Data);
        var clock = new MonthBoundaryClock();
        var sessions = new TrainingSessionService(new TrainingSessionRepository(store),
            new ClientRepository(store), new TrainerRepository(store), new GymRepository(store), clock);

        Assert.Equal(new DateTime(2026, 9, 1, 1, 0, 0), clock.GetLocalNow().DateTime);
        var result = await sessions.GetCurrentMonthByGymAsync(1, TestContext.Current.CancellationToken);
        Assert.NotNull(result);
        Assert.Equal([1, 2, 3], result.Select(session => session.Id));
    }

    /// <summary>
    /// Часы для проверки смены месяца в часовом поясе клуба.
    /// </summary>
    private sealed class MonthBoundaryClock : TimeProvider
    {
        /// <inheritdoc />
        public override TimeZoneInfo LocalTimeZone => new ClubTimeProvider().LocalTimeZone;

        /// <inheritdoc />
        public override DateTimeOffset GetUtcNow() => new(2026, 8, 31, 21, 0, 0, TimeSpan.Zero);
    }

    /// <summary>
    /// Часы с фиксированным моментом для проверки доступности зала.
    /// </summary>
    /// <param name="now">Момент, в который проверяется зал.</param>
    private sealed class FixedClock(DateTime now) : TimeProvider
    {
        /// <inheritdoc />
        public override DateTimeOffset GetUtcNow() => new DateTimeOffset(now).ToUniversalTime();
    }
}
