using System.Net;
using System.Net.Http.Json;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Analytics;

/// <summary>
/// Проверяет доступность зала с учётом границ интервалов существующих броней
/// </summary>
public class HallAvailabilityEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Начало и внутренняя точка интервала означают занятость, а его окончание - доступность
    /// </summary>
    [Theory]
    [InlineData("2026-09-15T09:59:00", true)]
    [InlineData("2026-09-15T10:00:00", false)]
    [InlineData("2026-09-15T10:30:00", false)]
    [InlineData("2026-09-15T12:59:00", false)]
    [InlineData("2026-09-15T13:00:00", true)]
    public async Task Get_ShouldRespectBookingBoundaries(string dateTime, bool expectedAvailable)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/analytics/halls/{TestData.CrossFitHallId}/availability?dateTime={dateTime}",
            cancellationToken);
        var isAvailable = await response.Content.ReadFromJsonAsync<bool>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedAvailable, isAvailable);
    }

    /// <summary>
    /// Проверка доступности несуществующего зала возвращает 404
    /// </summary>
    [Fact]
    public async Task Get_WhenHallDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/analytics/halls/{int.MaxValue}/availability?dateTime=2026-09-15T10:00:00",
            TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
