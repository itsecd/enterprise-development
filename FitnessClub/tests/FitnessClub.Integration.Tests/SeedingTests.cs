using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests;

/// <summary>
/// Проверяет, что миграции заполняют новую базу всеми ожидаемыми начальными данными
/// </summary>
public class SeedingTests(ApiFixture fixture)
{
    /// <summary>
    /// Каждая таблица содержит полный набор сущностей из начальных данных
    /// </summary>
    [Theory]
    [InlineData("bookings", 21)]
    [InlineData("clients", 12)]
    [InlineData("halls", 10)]
    [InlineData("specializations", 10)]
    [InlineData("trainers", 10)]
    public async Task GetAll_ShouldReturnExpectedSeedCount(string route, int expectedCount)
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/{route}",
            TestContext.Current.CancellationToken);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>(
            TestJson.Options,
            TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Array, result.ValueKind);
        Assert.Equal(expectedCount, result.GetArrayLength());
    }

    /// <summary>
    /// Пятый начальный зал имеет ожидаемые идентификатор и название, используемые аналитическими тестами
    /// </summary>
    [Fact]
    public async Task CrossFitHall_ShouldHaveExpectedSeedIdentity()
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/halls/{TestData.CrossFitHallId}",
            TestContext.Current.CancellationToken);
        var hall = await response.Content.ReadFromJsonAsync<HallDto>(
            TestJson.Options,
            TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(hall);
        Assert.Equal(TestData.CrossFitHallId, hall.Id);
        Assert.Equal("Кросс-фитнес студия", hall.Name);
    }
}
