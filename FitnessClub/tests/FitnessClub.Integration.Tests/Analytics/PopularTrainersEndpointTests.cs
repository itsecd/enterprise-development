using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Analytics;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Analytics;

/// <summary>
/// Проверяет рейтинг тренеров по количеству бронирований на реальной базе данных
/// </summary>
public class PopularTrainersEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Топ пять сортируется по убыванию числа бронирований, а при равенстве - по айди
    /// </summary>
    [Fact]
    public async Task Get_ShouldReturnOrderedBookingCounts()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var expectedFullNames = new[]
        {
            "Смирнов Алексей Владимирович",
            "Голубочкин Дмитрий Олегович",
            "Кондратьева Екатерина Алексеевна",
            "Золотов Иван Сергеевич",
            "Иванов Евстафий Алексеевич"
        };
        var expectedBookingCounts = new[] { 5, 4, 3, 2, 2 };
        // Act
        using var response = await fixture.Client.GetAsync(
            "/api/analytics/popular-trainers?count=5",
            cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<List<PopularTrainerDto>>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.Equal(expectedFullNames, result.Select(trainer => trainer.TrainerFullName));
        Assert.Equal(expectedBookingCounts, result.Select(trainer => trainer.BookingCount));
    }

    /// <summary>
    /// Нулевой размер рейтинга отклоняется со статусом 400
    /// </summary>
    [Fact]
    public async Task Get_WithZeroCount_ShouldReturnBadRequest()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await fixture.Client.GetAsync(
            "/api/analytics/popular-trainers?count=0",
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
