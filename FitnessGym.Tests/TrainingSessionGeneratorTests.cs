using FitnessGym.Contracts.Import;
using FitnessGym.Generator;
using Xunit;

namespace FitnessGym.Tests;

/// <summary>
/// Тесты генератора записей на персональные занятия
/// </summary>
public class TrainingSessionGeneratorTests
{
    private static readonly TrainingReferences References = new(
        [1, 2, 3],
        [101, 102],
        ["Gym", "Pool"]);

    /// <summary>
    /// Проверяет, что генератор создаёт заданное число корректных записей
    /// </summary>
    [Fact]
    public void Generate_ValidReferences_ReturnsRequestedSessions()
    {
        // arrange
        const int sessionCount = 25;
        var generator = new TrainingSessionGenerator();
        var firstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // act
        var sessions = generator.Generate(References, sessionCount);

        // assert
        Assert.Equal(sessionCount, sessions.Count);

        Assert.All(sessions, session =>
        {
            Assert.Contains(session.ClientId, References.ClientIds);
            Assert.Contains(session.TrainerId, References.TrainerIds);
            Assert.Contains(session.Hall, References.Halls);
            Assert.True(session.EndsTraining > session.StartsTraining);
            Assert.InRange(session.EndsTraining - session.StartsTraining, TimeSpan.FromMinutes(45), TimeSpan.FromMinutes(90));
            Assert.Equal(firstDay.Year, session.StartsTraining.Year);
            Assert.Equal(firstDay.Month, session.StartsTraining.Month);
        });
    }

    /// <summary>
    /// Проверяет, что без справочных данных генерация невозможна
    /// </summary>
    [Fact]
    public void Generate_EmptyReferences_ThrowsArgumentException()
    {
        // arrange
        var generator = new TrainingSessionGenerator();
        var emptyReferences = new TrainingReferences([], [], []);

        // act
        var exception = Record.Exception(() => generator.Generate(emptyReferences, 5));

        // assert
        Assert.IsType<ArgumentException>(exception);
    }
}
