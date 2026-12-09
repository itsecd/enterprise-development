using Hotel.Application.Contracts.Booking;
using Hotel.Application.Contracts.Client;
using Hotel.Application.Contracts.RoomType;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Инитеграционные тесты Api приложения
/// </summary>
public class ApiIntegrationTests : IClassFixture<ApiAppHostFixture>
{
    private readonly ApiAppHostFixture _fixture;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;

    public ApiIntegrationTests(ApiAppHostFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.App.CreateHttpClient("apiservice");
        _options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };
    }

    /// <summary>
    /// Тест сидированных данных
    /// </summary>
    [Fact]
    public async Task GetBookings_ShouldReturnSeededData()
    {
        await _fixture.App.ResourceNotifications
            .WaitForResourceHealthyAsync("apiservice", CancellationToken.None);

        var response = await _client.GetAsync("/api/clients", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        var clients = await response.Content
            .ReadFromJsonAsync<List<ClientResponseDto>>(_options, TestContext.Current.CancellationToken);

        Assert.NotNull(clients);
        Assert.True(clients.Count == 10, "TestData must have 10 clients.");
    }

    /// <summary>
    /// Тест работы аналитической функции
    /// </summary>
    [Fact]
    public async Task GetAnalytics_ShouldReturnSuccess()
    {
        await _fixture.App.ResourceNotifications
            .WaitForResourceHealthyAsync("apiservice", TestContext.Current.CancellationToken);

        var response = await _client.GetAsync(
            "/api/analytics/top5-rooms", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.NotNull(result);
    }

    /// <summary>
    /// Проверка корректности всех CRUD операций
    /// </summary>
    [Fact]
    public async Task FullCrudCycle_ShouldWorkCorrectly()
    {
        await _fixture.App.ResourceNotifications
            .WaitForResourceHealthyAsync("apiservice", TestContext.Current.CancellationToken);

        var newRoomType = new RoomTypeCreateUpdateDto(
            22, 3, true, true, 3333, Hotel.Domain.Shared.Enums.RoomCategory.Comfort);
        var createResponse = await _client.
            PostAsJsonAsync("/api/roomtypes", newRoomType, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdRoomType = await createResponse.Content.
            ReadFromJsonAsync<RoomTypeResponseDto>(_options, TestContext.Current.CancellationToken);
        Assert.NotNull(createdRoomType);
        Assert.True(createdRoomType.Id > 0);

        var getResponse = await _client.GetAsync(
            $"/api/roomtypes/{createdRoomType.Id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateRoomType = new RoomTypeCreateUpdateDto(
            28, 4, true, true, 4500, Hotel.Domain.Shared.Enums.RoomCategory.Comfort);
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/roomtypes/{createdRoomType.Id}", updateRoomType, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var getUpdatedResponse = await _client.GetAsync(
            $"/api/roomtypes/{createdRoomType.Id}", TestContext.Current.CancellationToken);
        var updatedResponse = await getUpdatedResponse.Content
            .ReadFromJsonAsync<RoomTypeResponseDto>(_options, TestContext.Current.CancellationToken);
        Assert.Equal(4u, updatedResponse?.Beds);

        var deleteResponse = await _client.DeleteAsync(
            $"/api/roomtypes/{createdRoomType.Id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getDeletedResponse = await _client.GetAsync(
            $"/api/roomtypes/{createdRoomType.Id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, getDeletedResponse.StatusCode);
    }

    /// <summary>
    /// Проверка на ошибку при создании некорректно записи
    /// </summary>
    [Fact]
    public async Task CreateBooking_WithInvalidData_ShouldReturnBadRequest()
    {
        await _fixture.App.ResourceNotifications
            .WaitForResourceHealthyAsync("apiservice", CancellationToken.None);

        var invalidBooking = new BookingCreateUpdateDto(1, 1, DateOnly.FromDateTime(DateTime.Today), 0);

        var response = await _client.PostAsJsonAsync(
            "/api/bookings", invalidBooking, TestContext.Current.CancellationToken );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}