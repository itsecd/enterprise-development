using System.Net;
using System.Net.Http.Json;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests.Entities;

/// <summary>
/// Проверяет сохранение бронирований, валидацию ссылок и доступность расписания
/// </summary>
public class BookingEndpointsTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    private static readonly DateTime _bookingStart = new(2090, 7, 10, 10, 0, 0);

    /// <summary>
    /// Созданное бронирование возвращается из базы с указанными связями, временем и длительностью
    /// </summary>
    [Fact]
    public async Task Create_WithValidData_ShouldPersistBooking()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var payload = await CreateBookingPayloadAsync(cancellationToken);
        // Act
        var created = await CreateAsync<BookingDto>("bookings", payload, cancellationToken);
        var persisted = await GetByIdAsync<BookingDto>("bookings", created.Id, cancellationToken);
        // Assert
        Assert.Equal(payload.ClientId, persisted.ClientId);
        Assert.Equal(payload.TrainerId, persisted.TrainerId);
        Assert.Equal(payload.HallId, persisted.HallId);
        Assert.Equal(payload.DateTime, persisted.DateTime);
        Assert.Equal(payload.Duration, persisted.Duration);
    }

    /// <summary>
    /// Пересекающаяся бронь возвращает 409 при занятости клиента, тренера или зала
    /// </summary>
    [Theory]
    [InlineData("client")]
    [InlineData("trainer")]
    [InlineData("hall")]
    public async Task Create_WithOverlappingResource_ShouldReturnConflict(string resource)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var clients = await GetAllAsync<ClientDto>("clients", cancellationToken);
        var trainers = await GetAllAsync<TrainerDto>("trainers", cancellationToken);
        var halls = await GetAllAsync<HallDto>("halls", cancellationToken);
        var original = new BookingEditDto
        {
            ClientId = clients[0].Id,
            TrainerId = trainers[0].Id,
            HallId = halls[0].Id,
            DateTime = _bookingStart,
            IsTrial = false,
            Duration = TimeSpan.FromMinutes(60)
        };
        await CreateAsync<BookingDto>("bookings", original, cancellationToken);
        var otherClientId = clients.First(client => client.Id != original.ClientId).Id;
        var otherTrainerId = trainers.First(trainer => trainer.Id != original.TrainerId).Id;
        var otherHallId = halls.First(hall => hall.Id != original.HallId).Id;
        var overlapping = resource switch
        {
            "client" => original with
            {
                TrainerId = otherTrainerId,
                HallId = otherHallId,
                DateTime = _bookingStart.AddMinutes(30)
            },
            "trainer" => original with
            {
                ClientId = otherClientId,
                HallId = otherHallId,
                DateTime = _bookingStart.AddMinutes(30)
            },
            "hall" => original with
            {
                ClientId = otherClientId,
                TrainerId = otherTrainerId,
                DateTime = _bookingStart.AddMinutes(30)
            },
            _ => throw new ArgumentOutOfRangeException(nameof(resource), resource, null)
        };
        // Act
        using var response = await PostAsync("bookings", overlapping, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    /// <summary>
    /// Бронирование, начинающееся ровно в момент окончания предыдущего, создаётся без конфликта
    /// </summary>
    [Fact]
    public async Task Create_StartingAtPreviousEnd_ShouldCreateAdjacentBooking()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = await CreateBookingPayloadAsync(cancellationToken);
        // Act
        var first = await CreateAsync<BookingDto>("bookings", original, cancellationToken);
        var adjacent = original with { DateTime = original.DateTime.Add(original.Duration) };
        var second = await CreateAsync<BookingDto>("bookings", adjacent, cancellationToken);
        // Assert
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(first.DateTime + first.Duration, second.DateTime);
    }

    /// <summary>
    /// Обновление собственных признаков брони без смены интервала не вызывает конфликт с самой собой
    /// </summary>
    [Fact]
    public async Task Update_WithoutChangingSchedule_ShouldExcludeBookingFromConflictCheck()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = await CreateBookingPayloadAsync(cancellationToken);
        var created = await CreateAsync<BookingDto>("bookings", original, cancellationToken);
        var updated = original with { IsTrial = !original.IsTrial };
        // Act
        using var response = await PutAsync("bookings", created.Id, updated, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<BookingDto>(TestJson.Options, cancellationToken);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(updated.IsTrial, result.IsTrial);
        Assert.Equal(original.DateTime, result.DateTime);
    }

    /// <summary>
    /// Бронирование с несуществующим клиентом, тренером или залом возвращает 404
    /// </summary>
    [Theory]
    [InlineData("client")]
    [InlineData("trainer")]
    [InlineData("hall")]
    public async Task Create_WithMissingReference_ShouldReturnNotFound(string resource)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = await CreateBookingPayloadAsync(cancellationToken);
        var payload = resource switch
        {
            "client" => original with { ClientId = int.MaxValue },
            "trainer" => original with { TrainerId = int.MaxValue },
            "hall" => original with { HallId = int.MaxValue },
            _ => throw new ArgumentOutOfRangeException(nameof(resource), resource, null)
        };
        // Act
        using var response = await PostAsync("bookings", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.NotFound, cancellationToken);
    }

    /// <summary>
    /// Длительность меньше допустимых 30 минут отклоняется со статусом 400
    /// </summary>
    [Fact]
    public async Task Create_WithTooShortDuration_ShouldReturnBadRequest()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var payload = await CreateBookingPayloadAsync(cancellationToken) with
        {
            Duration = TimeSpan.FromMinutes(15)
        };
        // Act
        using var response = await PostAsync("bookings", payload, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.BadRequest, cancellationToken);
    }

    /// <summary>
    /// Пересекающееся бронирование в занятом зале возвращает 409
    /// </summary>
    [Fact]
    public async Task Create_WhenHallIsStillOccupied_ShouldReturnConflict()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var clients = await GetAllAsync<ClientDto>("clients", cancellationToken);
        var trainers = await GetAllAsync<TrainerDto>("trainers", cancellationToken);
        var halls = await GetAllAsync<HallDto>("halls", cancellationToken);
        var original = new BookingEditDto
        {
            ClientId = clients[0].Id,
            TrainerId = trainers[0].Id,
            HallId = halls[0].Id,
            DateTime = _bookingStart.AddMinutes(45),
            IsTrial = false,
            Duration = TimeSpan.FromMinutes(30)
        };
        var overlapping = original with
        {
            ClientId = clients[1].Id,
            TrainerId = trainers[1].Id,
            DateTime = original.DateTime.AddMinutes(15)
        };
        await CreateAsync<BookingDto>("bookings", original, cancellationToken);
        // Act
        using var response = await PostAsync("bookings", overlapping, cancellationToken);
        // Assert
        await AssertProblemStatusAsync(response, HttpStatusCode.Conflict, cancellationToken);
    }

    private async Task<BookingEditDto> CreateBookingPayloadAsync(CancellationToken cancellationToken)
    {
        var clients = await GetAllAsync<ClientDto>("clients", cancellationToken);
        var trainers = await GetAllAsync<TrainerDto>("trainers", cancellationToken);
        var halls = await GetAllAsync<HallDto>("halls", cancellationToken);
        return new BookingEditDto
        {
            ClientId = clients[0].Id,
            TrainerId = trainers[0].Id,
            HallId = halls[0].Id,
            DateTime = _bookingStart,
            IsTrial = false,
            Duration = TimeSpan.FromMinutes(60)
        };
    }
}
