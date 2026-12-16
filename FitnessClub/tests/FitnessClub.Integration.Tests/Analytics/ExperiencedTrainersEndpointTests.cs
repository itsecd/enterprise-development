using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Analytics;

/// <summary>
/// Проверяет запрос тренеров с минимальным стажем через API, EF Core и MySQL
/// </summary>
public class ExperiencedTrainersEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Возвращаются только тренеры со стажем не менее пяти лет в порядке их идентификаторов
    /// </summary>
    [Fact]
    public async Task Get_WithMinimumExperience_ShouldReturnMatchingTrainersInSeedOrder()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var expectedFullNames = new[]
        {
            "Золотов Иван Сергеевич",
            "Смирнов Алексей Владимирович",
            "Голубочкин Дмитрий Олегович",
            "Петрова Мария Владимировна",
            "Иванов Евстафий Алексеевич",
            "Ярослав Юрьевич Дронов",
            "Сергеев Алексей Владимирович",
            "Александрова Мария Сергеевна"
        };
        // Act
        using var response = await fixture.Client.GetAsync(
            "/api/analytics/experienced-trainers?minimumExperience=5",
            cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<List<TrainerDto>>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedFullNames, result.Select(trainer => trainer.FullName));
        Assert.All(result, trainer => Assert.True(trainer.Experience >= 5));
    }

    /// <summary>
    /// Отрицательный минимальный стаж отклоняется со статусом 400
    /// </summary>
    [Fact]
    public async Task Get_WithNegativeMinimumExperience_ShouldReturnBadRequest()
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(
            "/api/analytics/experienced-trainers?minimumExperience=-1",
            TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
