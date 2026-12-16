using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Analytics;

/// <summary>
/// Проверяет выборку клиентов с просроченными абонементами на заданную дату
/// </summary>
public class OverdueSubscriptionsEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Возвращаются только просроченные абонементы, отсортированные по полному имени
    /// </summary>
    [Fact]
    public async Task Get_ShouldReturnOverdueClientsOrderedByFullName()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var asOfDate = new DateOnly(2026, 9, 15);
        var expectedFullNames = new[]
        {
            "А Анастасия Владимировна",
            "Бурдюк Артем Сергеевич",
            "Кузнецова Елена Владимировна",
            "Смирнова Анна Пампамовна"
        };
        // Act
        using var response = await fixture.Client.GetAsync(
            $"/api/analytics/overdue-subscriptions?asOfDate={asOfDate:yyyy-MM-dd}",
            cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<List<ClientDto>>(
            TestJson.Options,
            cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(expectedFullNames, result.Select(client => client.FullName));
        Assert.All(result, client => Assert.True(client.SubscriptionEnd < asOfDate));
    }
}
