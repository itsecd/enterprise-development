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
    /// Консьюмер сохраняет корректную запись из Kafka в PostgreSQL.
    /// </summary>
    [Fact]
    public async Task ConsumeAsync_ValidMessage_PersistsAppointment()
    {
        using var timeout = CreateTimeout();
        var cancellationToken = timeout.Token;
        var appointment = CreateAppointment(dayOffset: 0);

        await PublishAsync(cancellationToken, Serialize(appointment));

        var created = await WaitForAppointmentAsync(appointment, cancellationToken);
        Assert.True(created.Id > 0);
        await DeleteAppointmentAsync(created.Id, cancellationToken);
    }

    /// <summary>
    /// Повреждённый JSON пропускается, а следующее корректное сообщение сохраняется.
    /// </summary>
    [Fact]
    public async Task ConsumeAsync_InvalidJson_SkipsAndPersistsNextValidAppointment()
    {
        using var timeout = CreateTimeout();
        var cancellationToken = timeout.Token;
        var appointment = CreateAppointment(dayOffset: 1);

        await PublishAsync(cancellationToken, "not-json", Serialize(appointment));

        var created = await WaitForAppointmentAsync(appointment, cancellationToken);
        Assert.True(created.Id > 0);
        await DeleteAppointmentAsync(created.Id, cancellationToken);
    }

    /// <summary>
    /// Сообщение с неизвестной ссылкой пропускается, а следующее корректное сообщение сохраняется.
    /// </summary>
    [Fact]
    public async Task ConsumeAsync_UnknownReference_SkipsAndPersistsNextValidAppointment()
    {
        using var timeout = CreateTimeout();
        var cancellationToken = timeout.Token;
        var unknownClient = CreateAppointment(dayOffset: 2, clientId: int.MaxValue);
        var validAppointment = CreateAppointment(dayOffset: 3);

        await PublishAsync(cancellationToken, Serialize(unknownClient), Serialize(validAppointment));

        var created = await WaitForAppointmentAsync(validAppointment, cancellationToken);
        Assert.True(created.Id > 0);
        await DeleteAppointmentAsync(created.Id, cancellationToken);
    }

    private static CancellationTokenSource CreateTimeout()
    {
        var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        return timeout;
    }

    private static AppointmentEditDto CreateAppointment(
        int dayOffset,
        int clientId = 1,
        int masterId = 1,
        int serviceId = 1) =>
        new()
        {
            ClientId = clientId,
            MasterId = masterId,
            ServiceId = serviceId,
            DateTime = DateTime.Today.AddYears(2).AddDays(dayOffset).AddHours(10),
            IsRegularClient = true
        };

    private static string Serialize(AppointmentEditDto appointment) =>
        JsonSerializer.Serialize(appointment, JsonSerializerOptions.Web);

    private async Task PublishAsync(CancellationToken cancellationToken, params string[] values)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = fixture.KafkaConnectionString,
            Acks = Acks.All,
            AllowAutoCreateTopics = true
        };
        using var producer = new ProducerBuilder<string, string>(config).Build();
        foreach (var value in values)
        {
            await producer.ProduceAsync(
                AppointmentTopic.Name,
                new Message<string, string> { Key = Guid.NewGuid().ToString("N"), Value = value },
                cancellationToken);
        }
    }

    private async Task<AppointmentDto> WaitForAppointmentAsync(
        AppointmentEditDto appointment,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            var appointments = await fixture.Client.GetFromJsonAsync<List<AppointmentDto>>(
                "/appointments",
                JsonOptions,
                cancellationToken) ?? [];
            var created = appointments.SingleOrDefault(a =>
                a.Client.Id == appointment.ClientId
                && a.Master.Id == appointment.MasterId
                && a.Service.Id == appointment.ServiceId
                && a.DateTime == appointment.DateTime
                && a.IsRegularClient == appointment.IsRegularClient);
            if (created is not null)
            {
                return created;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);
        }
    }

    private async Task DeleteAppointmentAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await fixture.Client.DeleteAsync($"/appointments/{id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
