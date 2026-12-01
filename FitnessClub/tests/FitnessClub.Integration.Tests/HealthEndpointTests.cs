using System.Net;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests;

/// <summary>
/// Проверяет готовность и работоспособность API, запущенного вместе с реальной базой данных
/// </summary>
public class HealthEndpointTests(ApiFixture fixture)
{
    /// <summary>
    /// Оба health check возвращают 200 и стандартный ответ Healthy
    /// </summary>
    [Theory]
    [InlineData("/health")]
    [InlineData("/alive")]
    public async Task Get_ShouldReturnHealthy(string url)
    {
        // Arrange
        // Act
        using var response = await fixture.Client.GetAsync(url, TestContext.Current.CancellationToken);
        var result = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", result);
    }
}
