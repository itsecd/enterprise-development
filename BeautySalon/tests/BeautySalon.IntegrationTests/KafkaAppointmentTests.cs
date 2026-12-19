using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BeautySalon.Contracts.Dto;
using BeautySalon.Contracts.Messaging;
using Confluent.Kafka;

namespace BeautySalon.IntegrationTests;

/// <summary>
/// Сквозная проверка получения записей из Kafka.
/// </summary>
public sealed class KafkaAppointmentTests(SalonAppFixture fixture) : IClassFixture<SalonAppFixture>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Консьюмер пропускает повреждённое сообщение и сохраняет следующую корректную запись в PostgreSQL.
    /// </summary>
    [Fact]
    public async Task Appointment_SkipsInvalidMessageAndPersistsNextValidAppointment()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        var cancellationToken = timeout.Token;
        var appointment = new AppointmentEditDto
        {
            ClientId = 1,
            MasterId = 1,
            ServiceId = 1,
            DateTime = DateTime.Today.AddYears(2).AddHours(10),
            IsRegularClient = true
        };

        var config = new ProducerConfig
        {
            BootstrapServers = fixture.KafkaConnectionString,
            Acks = Acks.All,
            AllowAutoCreateTopics = true
        };
        using var producer = new ProducerBuilder<string, string>(config).Build();
        await PublishAsync(producer, "not-json", cancellationToken);
        await PublishAsync(
            producer,
            JsonSerializer.Serialize(appointment, JsonSerializerOptions.Web),
            cancellationToken);

        AppointmentDto? created = null;
        while (created is null)
        {
            var appointments = await fixture.Client.GetFromJsonAsync<List<AppointmentDto>>(
                "/appointments",
                JsonOptions,
                cancellationToken) ?? [];
            created = appointments.SingleOrDefault(a =>
                a.Client.Id == appointment.ClientId
                && a.Master.Id == appointment.MasterId
                && a.Service.Id == appointment.ServiceId
                && a.DateTime == appointment.DateTime
                && a.IsRegularClient == appointment.IsRegularClient);
            if (created is null)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);
            }
        }

        using var response = await fixture.Client.DeleteAsync($"/appointments/{created.Id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static async Task PublishAsync(
        IProducer<string, string> producer,
        string value,
        CancellationToken cancellationToken)
    {
        await producer.ProduceAsync(
            AppointmentTopic.Name,
            new Message<string, string> { Key = Guid.NewGuid().ToString("N"), Value = value },
            cancellationToken);
    }
}
