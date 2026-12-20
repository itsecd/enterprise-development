using System.Net.Http.Json;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Integration.Tests.Infrastructure;
using Xunit;

namespace FitnessClub.Integration.Tests;

public sealed class KafkaBookingTests(ApiFixture fixture)
{
    [Fact]
    public async Task Bookings_ReplaysAreSavedOnce_InvalidMessagesGoToDeadLetterWithoutRetries()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        var token = timeout.Token;
        var broker = await fixture.GetKafkaConnectionAsync(token);
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = broker,
            EnableIdempotence = true,
            AllowAutoCreateTopics = false
        }).Build();
        using var deadLetters = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = broker,
            GroupId = Guid.NewGuid().ToString(),
            AutoOffsetReset = AutoOffsetReset.Earliest,
            AllowAutoCreateTopics = false
        }).Build();
        deadLetters.Subscribe("fitnessclub.bookings.dlt.v1");

        var booking = new BookingEditDto
        {
            ClientId = (await GetAllAsync<ClientDto>("clients"))[0].Id,
            TrainerId = (await GetAllAsync<TrainerDto>("trainers"))[0].Id,
            HallId = (await GetAllAsync<HallDto>("halls"))[0].Id,
            DateTime = new DateTime(2045, 6, 12, 14, 0, 0),
            Duration = TimeSpan.FromHours(1)
        };
        var body = JsonSerializer.Serialize(booking, JsonSerializerOptions.Web);
        var key = Guid.NewGuid().ToString("N");
        try
        {
            await SendAsync(key, body);
            await SendAsync(key, body);
            await SendAsync("replay", body);
            var reusedKey = await SendAsync(key,
                JsonSerializer.Serialize(booking with { DateTime = booking.DateTime.AddDays(1) }));
            var conflict = await SendAsync("conflict", JsonSerializer.Serialize(booking with { IsTrial = true }));
            var invalid = await SendAsync("invalid", JsonSerializer.Serialize(booking with { Duration = TimeSpan.Zero }));
            var malformed = await SendAsync("malformed", "{");

            // В тестовом топике одна партиция. Порядок записей сохраняется.
            foreach (var expected in new[] { reusedKey, conflict, invalid, malformed })
            {
                var record = deadLetters.Consume(token);
                var failure = JsonSerializer.Deserialize<DeadLetterMessage>(record.Message.Value);
                Assert.NotNull(failure);
                Assert.Equal(expected.Message.Key, failure.Key);
                Assert.Equal(expected.Topic, failure.SourceTopic);
                Assert.Equal(expected.Offset.Value, failure.Offset);
                Assert.Equal(expected.Message.Value, failure.Payload);
                Assert.Equal(0, failure.RetryCount);
            }

            var saved = Assert.Single(await GetAllAsync<BookingDto>("bookings"),
                b => b.DateTime == booking.DateTime && b.HallId == booking.HallId);
            Assert.True(saved.Id > 0);
            Assert.Equal(booking.ClientId, saved.ClientId);
            Assert.Equal(booking.TrainerId, saved.TrainerId);
            Assert.Equal(booking.Duration, saved.Duration);
            Assert.Equal(booking.IsTrial, saved.IsTrial);
        }
        finally
        {
            deadLetters.Close();
            var bookings = await fixture.Client.GetFromJsonAsync<BookingDto[]>(
                "api/bookings", TestContext.Current.CancellationToken);
            foreach (var item in bookings!.Where(b => b.HallId == booking.HallId &&
                (b.DateTime == booking.DateTime || b.DateTime == booking.DateTime.AddDays(1))))
            {
                using var response = await fixture.Client.DeleteAsync(
                    $"api/bookings/{item.Id}", TestContext.Current.CancellationToken);
                response.EnsureSuccessStatusCode();
            }
        }

        async Task<T[]> GetAllAsync<T>(string route) =>
            await fixture.Client.GetFromJsonAsync<T[]>($"api/{route}", TestJson.Options, token)
                ?? throw new InvalidDataException(route);

        Task<DeliveryResult<string, string>> SendAsync(string operationId, string value) =>
            producer.ProduceAsync("fitnessclub.bookings.v1",
                new Message<string, string> { Key = operationId, Value = value }, token);
    }
}
