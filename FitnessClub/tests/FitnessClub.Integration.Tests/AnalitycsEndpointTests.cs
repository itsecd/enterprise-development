using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessClub.Contracts.Dtos.Analytics;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests;
/// <summary>
/// Аналитические запросы через HTTP, EF Core и MySQL
/// </summary>
public class AnalyticsEndpointsTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    /// <summary>
    /// Id зала для кроссфита в сидах (Halls[4]), проверяется в SeedingTests
    /// </summary>
    private const int CrossFitHallId = 5;
    /// <summary>
    /// Вывести топ 5 наиболее популярных тренеров
    /// </summary>
    [Fact]
    public async Task MostPopularTrainers_ShouldBeOrderedByNumberOfBookings()
    {
        //Arrange
        var ct = TestContext.Current.CancellationToken;
        var url = "/api/analytics/popular-trainers?count=5";
        var expectedFullNames = new[]
        {
            "Смирнов Алексей Владимирович",
            "Голубочкин Дмитрий Олегович",
            "Кондратьева Екатерина Алексеевна",
            "Золотов Иван Сергеевич",
            "Иванов Евстафий Алексеевич"
        };
        var expectedBookingCounts = new[] { 5, 4, 3, 2, 2 };
        //Act
        using var response = await fixture.Client.GetAsync(url, ct);
        var result = await response.Content.ReadFromJsonAsync<List<PopularTrainerDto>>(_json, ct);
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedFullNames, result.Select(t => t.TrainerFullName));
        Assert.Equal(expectedBookingCounts, result.Select(t => t.BookingCount));
    }

    /// <summary>
    /// Проверить, является ли зал доступным в момент времени, с учётом границ брони
    /// </summary>
    [Theory]
    [InlineData("2026-09-15T09:59:00", true)]
    [InlineData("2026-09-15T10:00:00", false)]
    [InlineData("2026-09-15T10:30:00", false)]
    [InlineData("2026-09-15T12:59:00", false)]
    [InlineData("2026-09-15T13:00:00", true)]
    public async Task Hall_ShouldRespectBookingBoundaries(string dateTime, bool expectedAvailable)
    {
        //Arrange
        var ct = TestContext.Current.CancellationToken;
        var url = $"/api/analytics/halls/{CrossFitHallId}/availability?dateTime={dateTime}";
        //Act
        using var response = await fixture.Client.GetAsync(url, ct);
        var isAvailable = await response.Content.ReadFromJsonAsync<bool>(_json, ct);
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedAvailable, isAvailable);
    }
    /// <summary>
    /// Проверяет, что клиенты с просроченными абонементами возвращаются по ФИО.
    /// </summary>
    [Fact]
    public async Task ClientsWithOverdueSubscriptions_ShouldBeOrderedByFullName()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var asOfDate = new DateOnly(2026, 9, 15);
        var url = $"/api/analytics/overdue-subscriptions?asOfDate={asOfDate:yyyy-MM-dd}";
        var expectedFullNames = new[]
        {
            "А Анастасия Владимировна",
            "Бурдюк Артем Сергеевич",
            "Кузнецова Елена Владимировна",
            "Смирнова Анна Пампамовна"
        };
        // Act
        using var response = await fixture.Client.GetAsync(url, ct);
        var result = await response.Content.ReadFromJsonAsync<List<ClientDto>>(_json, ct);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedFullNames, result.Select(c => c.FullName));
    }
    /// <summary>
    /// Вывести информацию о всех тренерах, стаж работы которых не менее 5 лет. 
    /// </summary>
    [Fact]
    public async Task ExperiencedTrainers_ShouldHaveAtLeast5YearsExperience()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var url = "/api/analytics/experienced-trainers?minimumExperience=5";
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
        using var response = await fixture.Client.GetAsync(url, ct);
        var result = await response.Content.ReadFromJsonAsync<List<TrainerDto>>(_json, ct);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedFullNames, result.Select(t => t.FullName));
        Assert.All(result, trainer => Assert.True(trainer.Experience >= 5));
    }
    /// <summary>
    /// Вывести информацию о занятиях за текущий месяц, проходящих в выбранном зале.
    /// </summary>
    [Fact]
    public async Task SessionsInTheChosenHall_ShouldBeFilteredByCurrentMonth()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var asOfDate = new DateOnly(2026, 9, 15);
        var url = $"/api/analytics/bookings?hallId={CrossFitHallId}&dateInMonth={asOfDate:yyyy-MM-dd}";
        var expectedBookingDateTimes = new[]
        {
            new DateTime(2026, 9, 15, 10, 0, 0),
            new DateTime(2026, 9, 15, 11, 0, 0),
            new DateTime(2026, 9, 15, 12, 0, 0)
        };
        // Act
        using var response = await fixture.Client.GetAsync(url, ct);
        var result = await response.Content.ReadFromJsonAsync<List<BookingDto>>(_json, ct);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedBookingDateTimes, result.Select(b => b.DateTime));
    }
}