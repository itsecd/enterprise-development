using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Data.SqlClient;
using VetClinic.Contracts.Dto.Appointments;
using VetClinic.Contracts.Dto.Owners;
using VetClinic.Contracts.Dto.Vets;
using VetClinic.Contracts.Messages;
using VetClinic.Shared;

namespace VetClinic.IntegrationTests;

/// <summary>
/// Проверки API на настоящей базе SQL Server, поднятой через Aspire
/// </summary>
[Collection(ClinicCollection.Name)]
public class ApiTests(ClinicApplicationFixture fixture)
{
    private const string ConsumerGroup = "vetclinic-api";
    private readonly ClinicApplicationFixture _fixture = fixture;

    /// <summary>
    /// Миграции применились и начальные данные на месте
    /// </summary>
    [Fact]
    public async Task GetOwners_AfterStart_ReturnsSeedOwners()
    {
        var owners = await GetAsync<List<OwnerResponse>>("api/owners");

        Assert.True(owners.Count >= 10);
    }

    /// <summary>
    /// Без токена изменяющий запрос отклоняется
    /// </summary>
    [Fact]
    public async Task CreatePet_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _fixture.CreateAnonymousClient();
        using var response = await client.PostAsJsonAsync("api/pets", Pet(species: "Dog", breedId: 4),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// Порода другого вида не принимается: «Персидская» относится к кошкам
    /// </summary>
    [Fact]
    public async Task CreatePet_WithBreedOfAnotherSpecies_ReturnsBadRequest()
    {
        using var response = await _fixture.Api.PostAsJsonAsync("api/pets", Pet(species: "Dog", breedId: 4),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Вид породы, к которой привязаны питомцы, менять нельзя
    /// </summary>
    [Fact]
    public async Task UpdateBreed_SpeciesWithPetsAttached_ReturnsConflict()
    {
        using var response = await _fixture.Api.PutAsJsonAsync("api/breeds/1",
            new { name = "Лабрадор", species = "Cat" }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    /// <summary>
    /// Два запроса на один слот дают только одну запись, а перенос на занятый слот отклоняется
    /// </summary>
    [Fact]
    public async Task WriteAppointments_WithSameRoomAndTime_RejectsConflict()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        const string url = "api/appointments";
        var time = new DateTime(2026, 12, 1, 12, 0, 0);
        var first = new { dateTime = time, roomNumber = "783", petId = 1, vetId = 1, isRepeat = false };

        var responses = await Task.WhenAll(
            _fixture.Api.PostAsJsonAsync(url, first, cancellationToken),
            _fixture.Api.PostAsJsonAsync(url, first, cancellationToken));
        using var left = responses[0];
        using var right = responses[1];
        var created = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
        var appointment = Assert.IsType<AppointmentDto>(
            await created.Content.ReadFromJsonAsync<AppointmentDto>(cancellationToken));

        using var sameSlot = await _fixture.Api.PutAsJsonAsync(
            $"{url}/{appointment.Id}", first with { isRepeat = true }, cancellationToken);
        Assert.Equal(HttpStatusCode.OK, sameSlot.StatusCode);

        var second = await PostAsync<AppointmentDto>(url, first with { dateTime = time.AddHours(1) });
        using var move = await _fixture.Api.PutAsJsonAsync($"{url}/{second.Id}", first, cancellationToken);
        Assert.Equal(HttpStatusCode.Conflict, move.StatusCode);
        Assert.Equal(second.DateTime, (await GetAsync<AppointmentDto>($"{url}/{second.Id}")).DateTime);
    }

    /// <summary>
    /// Повтор номера паспорта врача отклоняется базой
    /// </summary>
    [Fact]
    public async Task CreateVet_WithDuplicatePassport_ReturnsConflict()
    {
        var vet = new
        {
            passportNumber = "4501 000001",
            fullName = "Тестов Тест Тестович",
            birthYear = 1990,
            workExperienceYears = 5
        };

        using var response = await _fixture.Api.PostAsJsonAsync("api/vets", vet, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    /// <summary>
    /// Удаление владельца удаляет его питомцев на стороне базы
    /// </summary>
    [Fact]
    public async Task DeleteOwner_RemovesHisPets()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var owner = await PostAsync<OwnerResponse>("api/owners", new
        {
            fullName = "Временный Владелец Тестович",
            address = "ул. Проверочная, 1",
            phone = "+79001234567"
        });
        var pet = await PostAsync<PetResponse>("api/pets", Pet(species: "Dog", breedId: 1, ownerId: owner.Id));

        using var deleteResponse = await _fixture.Api.DeleteAsync($"api/owners/{owner.Id}", cancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var petCheck = await _fixture.Api.GetAsync($"api/pets/{pet.Id}", cancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, petCheck.StatusCode);
    }

    /// <summary>
    /// Одновременное создание питомца и смена вида его породы не оставляют питомца с чужим видом
    /// </summary>
    [Fact]
    public async Task CreatePetAndChangeBreed_InParallel_KeepDataConsistent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var breed = await PostAsync<BreedResponse>("api/breeds", new { name = "Параллельная", species = "Dog" });

        var responses = await Task.WhenAll(
            _fixture.Api.PostAsJsonAsync("api/pets", Pet(species: "Dog", breedId: breed.Id), cancellationToken),
            _fixture.Api.PutAsJsonAsync($"api/breeds/{breed.Id}", new { name = "Параллельная", species = "Cat" }, cancellationToken));
        using var createPet = responses[0];
        using var changeBreed = responses[1];

        var allowed = (createPet.StatusCode == HttpStatusCode.Created && changeBreed.StatusCode == HttpStatusCode.Conflict)
            || (changeBreed.StatusCode == HttpStatusCode.OK && createPet.StatusCode == HttpStatusCode.BadRequest);
        Assert.True(allowed,
            $"неожиданные ответы: создание питомца {(int)createPet.StatusCode}, смена вида породы {(int)changeBreed.StatusCode}");

        var storedBreed = (await GetAsync<List<BreedResponse>>("api/breeds")).Single(item => item.Id == breed.Id);
        var pets = await GetAsync<List<PetResponse>>("api/pets");
        Assert.DoesNotContain(pets, pet => pet.BreedId == breed.Id && pet.Species != storedBreed.Species);
    }

    /// <summary>
    /// Неудачная запись повторно читается после устранения конфликта в SQL Server
    /// </summary>
    [Fact]
    public async Task ConsumeAsync_AfterDatabaseWriteFails_RetriesWithoutDuplicates()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        var cancellationToken = timeout.Token;
        var kafkaAddress = await _fixture.GetKafkaAddressAsync(cancellationToken);
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = kafkaAddress,
            AllowAutoCreateTopics = false,
            MessageTimeoutMs = 30000
        }).Build();
        using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = kafkaAddress }).Build();
        using var offsetReader = new ConsumerBuilder<Ignore, Ignore>(new ConsumerConfig
        {
            BootstrapServers = kafkaAddress,
            GroupId = ConsumerGroup,
            EnableAutoCommit = false
        }).Build();
        var contract = new AppointmentContract(
            Guid.NewGuid(),
            new OwnerContract("Тестовый Владелец Кафки", "ул. Проверочная, 2", "+79000000002"),
            new PetContract("Пальма", AnimalSpecies.Dog, 1, new DateTime(2022, 10, 10), 27),
            new VetContract("1000 234567", "Тестовый Ветеринар Кафки", 1985, 1, 12),
            new DateTime(2026, 11, 30, 13, 0, 0),
            "777",
            false);
        var pending = contract with
        {
            ExternalId = Guid.NewGuid(),
            Owner = contract.Owner with { FullName = "Владелец Повторно Обработанного Контракта" },
            Vet = contract.Vet with { PassportNumber = "1000 345678" },
            RoomNumber = "778"
        };
        var next = contract with
        {
            ExternalId = Guid.NewGuid(),
            Owner = contract.Owner with { FullName = "Владелец Следующего Питомца" },
            Vet = contract.Vet with { PassportNumber = "1000 456789" },
            RoomNumber = "779"
        };
        var partition = new TopicPartition(AppointmentContract.Topic, new Partition(0));

        await PublishAsync(contract);
        var duplicateRecord = await PublishAsync(contract);
        var initialConsumer = await WaitForGroupAsync(
            admin, offsetReader, partition, duplicateRecord.Offset.Value + 1, cancellationToken);
        Assert.NotNull(initialConsumer);

        await using var sql = new SqlConnection(await _fixture.GetDatabaseConnectionStringAsync(cancellationToken));
        await sql.OpenAsync(cancellationToken);
        await using var constraint = new SqlCommand(
            "ALTER TABLE [Vets] ADD CONSTRAINT [CK_TestRejectPassport] CHECK ([PassportNumber] <> N'1000 345678')", sql);
        await constraint.ExecuteNonQueryAsync(cancellationToken);
        DeliveryResult<string, string> nextRecord;
        try
        {
            var pendingRecord = await PublishAsync(pending);
            nextRecord = await PublishAsync(next);
            await WaitForGroupAsync(
                admin, offsetReader, partition, pendingRecord.Offset.Value, cancellationToken, initialConsumer);

            var beforeRetry = await GetAsync<List<AppointmentDto>>("api/appointments");
            Assert.DoesNotContain(beforeRetry,
                item => item.RoomNumber == pending.RoomNumber || item.RoomNumber == next.RoomNumber);
            var ownersBeforeRetry = await GetAsync<List<OwnerDto>>("api/owners");
            Assert.DoesNotContain(ownersBeforeRetry, owner => owner.FullName == pending.Owner.FullName);
        }
        finally
        {
            constraint.CommandText = "ALTER TABLE [Vets] DROP CONSTRAINT [CK_TestRejectPassport]";
            await constraint.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        await WaitForGroupAsync(admin, offsetReader, partition, nextRecord.Offset.Value + 1, cancellationToken);
        var appointments = await GetAsync<List<AppointmentDto>>("api/appointments");

        var saved = Assert.Single(appointments, item => item.RoomNumber == contract.RoomNumber);
        Assert.Equal(contract.DateTime, saved.DateTime);
        Assert.Equal(contract.IsRepeat, saved.IsRepeat);
        Assert.Single(appointments, item => item.RoomNumber == pending.RoomNumber);
        Assert.Single(appointments, item => item.RoomNumber == next.RoomNumber);
        var owners = await GetAsync<List<OwnerDto>>("api/owners");
        Assert.Single(owners, owner => owner.FullName == contract.Owner.FullName);
        Assert.Single(owners, owner => owner.FullName == pending.Owner.FullName);

        Task<DeliveryResult<string, string>> PublishAsync(AppointmentContract item) =>
            producer.ProduceAsync(partition, ToMessage(item), cancellationToken);
    }

    private static async Task<string?> WaitForGroupAsync(
        IAdminClient admin,
        IConsumer<Ignore, Ignore> offsetReader,
        TopicPartition partition,
        long expectedOffset,
        CancellationToken cancellationToken,
        string? previousConsumer = null)
    {
        var committed = Offset.Unset.Value;
        string? consumer = null;
        try
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                committed = Assert.Single(offsetReader.Committed([partition], TimeSpan.FromSeconds(5))).Offset.Value;
                if (previousConsumer is not null)
                {
                    Assert.True(committed <= expectedOffset,
                        $"Офсет {committed} прошёл запись {expectedOffset} до устранения сбоя записи в SQL Server");
                }

                if (committed >= expectedOffset)
                {
                    var groups = await admin.DescribeConsumerGroupsAsync(
                        [ConsumerGroup], new DescribeConsumerGroupsOptions { RequestTimeout = TimeSpan.FromSeconds(5) })
                        .WaitAsync(cancellationToken);
                    consumer = Assert.Single(groups.ConsumerGroupDescriptions).Members.SingleOrDefault()?.ConsumerId;
                    if (consumer != previousConsumer)
                    {
                        return consumer;
                    }
                }

                await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);
            }
        }
        catch (OperationCanceledException exception) when (!TestContext.Current.CancellationToken.IsCancellationRequested)
        {
            var expectedMember = previousConsumer is null
                ? "активный консьюмер"
                : $"выход консьюмера {previousConsumer} из группы";
            throw new TimeoutException(
                $"Ожидался офсет {expectedOffset} и {expectedMember} в группе {ConsumerGroup}. " +
                $"Последний офсет {committed}, консьюмер {consumer ?? "отсутствует"}",
                exception);
        }
    }

    /// <summary>
    /// Некорректные сообщения переносятся в отдельный топик, а следующий контракт сохраняется
    /// </summary>
    [Fact]
    public async Task ConsumeAsync_WithInvalidMessages_ArchivesMessagesAndContinues()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        var cancellationToken = timeout.Token;
        var kafkaAddress = await _fixture.GetKafkaAddressAsync(cancellationToken);
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = kafkaAddress,
            AllowAutoCreateTopics = false,
            MessageTimeoutMs = 30000
        }).Build();
        using var rejected = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = kafkaAddress,
            GroupId = "vetclinic-invalid-test",
            EnableAutoCommit = false,
            AllowAutoCreateTopics = false
        }).Build();

        var source = new TopicPartition(AppointmentContract.Topic, new Partition(0));
        var contract = new AppointmentContract(
            Guid.NewGuid(),
            new OwnerContract("Тестовый Владелец Питомца", "ул. Проверочная, 3", "+79000000003"),
            new PetContract("Рекс", AnimalSpecies.Dog, 1, new DateTime(2022, 11, 10), 25),
            new VetContract("1000 567890", "Тестовый Ветеринар Приема", 1986, 1, 12),
            new DateTime(2026, 11, 30, 14, 0, 0),
            "780",
            false);
        var invalid = contract with
        {
            RoomNumber = "781",
            Vet = contract.Vet with { PassportNumber = "1000 567893" }
        };
        await producer.ProduceAsync(source, ToMessage(contract), cancellationToken);
        Message<string, string>[] rejectedMessages =
        [
            new() { Key = Guid.NewGuid().ToString(), Value = "{" },
            ToMessage(invalid with { ExternalId = Guid.NewGuid(), Pet = invalid.Pet with { BreedId = int.MaxValue } }),
            ToMessage(invalid with { ExternalId = Guid.NewGuid(), Pet = invalid.Pet with { Species = AnimalSpecies.Cat } }),
            ToMessage(invalid with { ExternalId = Guid.NewGuid(), Vet = invalid.Vet with { SpecializationId = int.MaxValue } }),
            ToMessage(invalid with { ExternalId = Guid.NewGuid(), Vet = contract.Vet }),
            ToMessage(contract with { ExternalId = Guid.NewGuid(), Vet = contract.Vet with { PassportNumber = "1000 567891" } })
        ];
        var sent = new List<DeliveryResult<string, string>>();
        foreach (var message in rejectedMessages)
        {
            sent.Add(await producer.ProduceAsync(source, message, cancellationToken));
        }

        var next = invalid with
        {
            ExternalId = Guid.NewGuid(),
            Vet = contract.Vet with { PassportNumber = "1000 567892" },
            RoomNumber = "782"
        };
        await producer.ProduceAsync(source, ToMessage(next), cancellationToken);

        var appointments = await WaitForAppointmentsAsync(item => item.RoomNumber == next.RoomNumber, cancellationToken);
        Assert.Single(appointments, item => item.RoomNumber == contract.RoomNumber);
        Assert.DoesNotContain(appointments, item => item.RoomNumber == invalid.RoomNumber);
        rejected.Assign(new TopicPartitionOffset(AppointmentContract.DeadLetterTopic, new Partition(0), Offset.Beginning));
        foreach (var original in sent)
        {
            Message<string, string> archived;
            do
            {
                archived = rejected.Consume(cancellationToken).Message;
            } while (archived.Key != original.Message.Key);

            Assert.Equal(original.Message.Value, archived.Value);
            Assert.Equal(original.TopicPartitionOffset.ToString(),
                Encoding.UTF8.GetString(archived.Headers.GetLastBytes("source-offset")));
        }
    }

    /// <summary>
    /// Генератор продолжает расписание после перезапуска при наличии некорректной записи в топике
    /// </summary>
    [Fact]
    public async Task GenerateAppointments_AfterRestart_ContinuesSchedule()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        var cancellationToken = timeout.Token;
        var today = DateTime.Today;

        var appointments = await WaitForAppointmentsAsync(IsGenerated, cancellationToken);
        var generated = appointments.First(IsGenerated);
        Assert.All(appointments.Where(IsGenerated), item => Assert.False(item.IsRepeat));
        var vet = await GetAsync<VetDto>($"api/vets/{generated.VetId}");
        Assert.Equal(3, vet.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);

        await _fixture.SetGeneratorRunningAsync(start: false, cancellationToken);
        var kafkaAddress = await _fixture.GetKafkaAddressAsync(cancellationToken);
        var partition = new TopicPartition(AppointmentContract.Topic, new Partition(0));
        using var producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = kafkaAddress,
            AllowAutoCreateTopics = false,
            MessageTimeoutMs = 30000
        }).Build();
        await producer.ProduceAsync(partition, new Message<string, string>
        {
            Key = Guid.NewGuid().ToString(),
            Value = "{"
        }, cancellationToken);

        using var reader = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = kafkaAddress,
            GroupId = "vetclinic-schedule-test",
            EnableAutoCommit = false
        }).Build();
        var beforeRestart = reader.QueryWatermarkOffsets(partition, TimeSpan.FromSeconds(5)).High;
        reader.Assign(new TopicPartitionOffset(partition, Offset.Beginning));
        await _fixture.SetGeneratorRunningAsync(start: true, cancellationToken);

        var previousIds = new HashSet<Guid>();
        var previousSlots = new HashSet<(DateTime, string)>();
        while (true)
        {
            var message = reader.Consume(cancellationToken);
            AppointmentContract? contract;
            try
            {
                contract = JsonSerializer.Deserialize<AppointmentContract>(
                    message.Message.Value ?? string.Empty, JsonSerializerOptions.Web);
            }
            catch (JsonException) when (message.Offset < beforeRestart)
            {
                continue;
            }

            if (contract is null || !IsGeneratorRoom(contract.RoomNumber))
            {
                continue;
            }

            var slot = (contract.DateTime, contract.RoomNumber);
            if (message.Offset < beforeRestart)
            {
                previousIds.Add(contract.ExternalId);
                previousSlots.Add(slot);
            }
            else if (!previousIds.Contains(contract.ExternalId))
            {
                Assert.NotEmpty(previousSlots);
                Assert.DoesNotContain(slot, previousSlots);
                await WaitForAppointmentsAsync(item => (item.DateTime, item.RoomNumber) == slot, cancellationToken);
                break;
            }
        }

        bool IsGenerated(AppointmentDto item) =>
            item.DateTime.Date > today && IsGeneratorRoom(item.RoomNumber);

        static bool IsGeneratorRoom(string room) => room is "101" or "102" or "205";
    }

    private static Message<string, string> ToMessage(AppointmentContract item) => new()
    {
        Key = item.ExternalId.ToString(),
        Value = JsonSerializer.Serialize(item, JsonSerializerOptions.Web)
    };

    private async Task<List<AppointmentDto>> WaitForAppointmentsAsync(
        Func<AppointmentDto, bool> condition, CancellationToken cancellationToken)
    {
        while (true)
        {
            var appointments = await _fixture.Api.GetFromJsonAsync<List<AppointmentDto>>("api/appointments", cancellationToken)
                ?? throw new InvalidOperationException("API не вернул список записей на приём");
            if (appointments.Any(condition))
            {
                return appointments;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
        }
    }

    private static object Pet(string species, int breedId, int ownerId = 1) => new
    {
        nickname = "Проверка",
        species,
        breedId,
        birthDate = "2020-01-01",
        weight = 10,
        ownerId
    };

    private async Task<T> GetAsync<T>(string url) =>
        (await _fixture.Api.GetFromJsonAsync<T>(url, TestContext.Current.CancellationToken))!;

    private async Task<T> PostAsync<T>(string url, object body)
    {
        using var response = await _fixture.Api.PostAsJsonAsync(url, body, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(TestContext.Current.CancellationToken))!;
    }

    /// <summary>
    /// Владелец из ответа API
    /// </summary>
    /// <param name="Id">Идентификатор</param>
    private sealed record OwnerResponse(int Id);

    /// <summary>
    /// Питомец из ответа API
    /// </summary>
    /// <param name="Id">Идентификатор</param>
    /// <param name="BreedId">Идентификатор породы</param>
    /// <param name="Species">Вид питомца</param>
    private sealed record PetResponse(int Id, int? BreedId, string Species);

    /// <summary>
    /// Порода из ответа API
    /// </summary>
    /// <param name="Id">Идентификатор</param>
    /// <param name="Species">Вид животного</param>
    private sealed record BreedResponse(int Id, string Species);
}
