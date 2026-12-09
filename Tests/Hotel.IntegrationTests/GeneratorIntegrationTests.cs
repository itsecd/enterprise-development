using Hotel.Application.Contracts.Booking;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Интеграционный тест генератора на gRPC
/// </summary>
public class GeneratorIntegrationTests : IClassFixture<GeneratorAppHostFixture>
{
    private readonly GeneratorAppHostFixture _fixture;
    private readonly JsonSerializerOptions _options;

    public GeneratorIntegrationTests(GeneratorAppHostFixture fixture)
    {
        _fixture = fixture;
        _options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };
    }

    /// <summary>
    /// Тест на добавление записей генератором
    /// </summary>
    [Fact]
    public async Task Generator_ShouldPushDataToApi_AndApiShouldSaveIt()
    {
        await _fixture.App.ResourceNotifications.WaitForResourceHealthyAsync("generator", CancellationToken.None);

        await Task.Delay(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        var client = _fixture.App.CreateHttpClient("apiservice");
        var response = await client.GetAsync("/api/bookings", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        var bookings = await response.Content
            .ReadFromJsonAsync<List<BookingResponseDto>>(_options, TestContext.Current.CancellationToken);

        Assert.True(bookings!.Count > 15, "Generator don't append any bookings.");
    }
}