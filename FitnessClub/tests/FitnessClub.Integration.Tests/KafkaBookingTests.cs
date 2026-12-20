using System.Text.Json;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests;

public sealed class KafkaBookingTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    [Fact(Timeout = 60000)]
    public async Task Replay_SavesOneBooking_OnlyDifferentBookingGoesToDeadLetter()
    {
        // Arrange
        var token = TestContext.Current.CancellationToken;
        using var kafka = new KafkaTestClient(await Fixture.GetKafkaConnectionAsync(token));
        var booking = await CreateBookingAsync(token);
        var body = JsonSerializer.Serialize(booking, TestJson.Options);
        var conflict = JsonSerializer.Serialize(booking with { IsTrial = true }, TestJson.Options);

        // Act
        var first = await kafka.SendAsync(body, token);
        await kafka.SendAsync(body, token);
        var rejected = await kafka.SendAsync(conflict, token);

        // Assert
        var failure = kafka.ReadFailure(first.Offset, token);
        Assert.Equal(rejected.Message.Key, failure.Key);
        Assert.Contains("409", failure.ErrorMessage);
        var saved = Assert.Single(await GetAllAsync<BookingDto>("bookings", token),
            b => b.DateTime == booking.DateTime && b.HallId == booking.HallId);
        using var cleanup = await DeleteAsync("bookings", saved.Id, token);
        cleanup.EnsureSuccessStatusCode();
        Assert.Equal(booking.ClientId, saved.ClientId);
        Assert.Equal(booking.TrainerId, saved.TrainerId);
        Assert.Equal(booking.Duration, saved.Duration);
        Assert.Equal(booking.IsTrial, saved.IsTrial);
    }

    [Theory(Timeout = 60000)]
    [InlineData("{", "JsonException")]
    [InlineData("""{"clientId":1,"trainerId":1,"hallId":1,"dateTime":"2045-06-12T14:00:00","duration":"00:00:00"}""", "HttpRequestException")]
    public async Task InvalidMessage_DeadLetterContainsOriginalRecord(string payload, string error)
    {
        // Arrange
        var token = TestContext.Current.CancellationToken;
        using var kafka = new KafkaTestClient(await Fixture.GetKafkaConnectionAsync(token));

        // Act
        var sent = await kafka.SendAsync(payload, token);
        var failure = kafka.ReadFailure(sent.Offset, token);

        // Assert
        Assert.Equal(sent.Topic, failure.SourceTopic);
        Assert.Equal(sent.Partition.Value, failure.Partition);
        Assert.Equal(sent.Offset.Value, failure.Offset);
        Assert.Equal(sent.Message.Key, failure.Key);
        Assert.Equal(payload, failure.Payload);
        Assert.Equal(error, failure.ErrorType);
    }

    private async Task<BookingEditDto> CreateBookingAsync(CancellationToken token) => new()
    {
        ClientId = (await GetAllAsync<ClientDto>("clients", token))[0].Id,
        TrainerId = (await GetAllAsync<TrainerDto>("trainers", token))[0].Id,
        HallId = (await GetAllAsync<HallDto>("halls", token))[0].Id,
        DateTime = new DateTime(2045, 6, 12, 14, 0, 0),
        Duration = TimeSpan.FromHours(1)
    };
}
