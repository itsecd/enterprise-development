using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Analytics;

/// <summary>
/// Проверяет получение бронирований выбранного зала за календарный месяц
/// </summary>
public class HallBookingsEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Возвращаются три сентябрьские брони зала кроссфита в хронологическом порядке
    /// </summary>
    [Fact]
    public async Task Get_ShouldReturnOnlySelectedHallBookingsForMonth()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var dateInMonth = new DateOnly(2026, 9, 15);
        var expectedDateTimes = new[]
        {
            new DateTime(2026, 9, 15, 10, 0, 0),
            new DateTime(2026, 9, 15, 11, 0, 0),
            new DateTime(2026, 9, 15, 12, 0, 0)
        };
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/analytics/bookings?hallId={TestData.CrossFitHallId}&dateInMonth={dateInMonth:yyyy-MM-dd}",
            cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<List<BookingDto>>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedDateTimes, result.Select(booking => booking.DateTime));
        Assert.All(result, booking => Assert.Equal(TestData.CrossFitHallId, booking.HallId));
    }

    /// <summary>
    /// Запрос бронирований несуществующего зала возвращает 404
    /// </summary>
    [Fact]
    public async Task Get_WhenHallDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/analytics/bookings?hallId={int.MaxValue}&dateInMonth=2026-09-15",
            TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
