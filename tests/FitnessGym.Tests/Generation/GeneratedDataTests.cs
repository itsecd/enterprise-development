using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FitnessGym.Application.Services;
using FitnessGym.Contracts.Dto;
using FitnessGym.Contracts.Generation;
using FitnessGym.Generator;

namespace FitnessGym.Tests.Generation;

public class GeneratedDataTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void GeneratorShouldProduceValidConnectedContracts(int size)
    {
        var now = new DateTime(2026, 11, 12, 12, 0, 0);
        for (var seed = 0; seed < 10; seed++)
        {
            var batch = new ClubDataGenerator(seed).CreateBatch(size, now);
            GeneratedDataValidator.Validate(batch);
            Assert.Equal(size, batch.Specializations.Count);
            Assert.Equal(size, batch.Clients.Count);
            Assert.Equal(size, batch.Trainers.Count);
            Assert.Equal(size, batch.Clients.Select(client => client.PassportNumber).Distinct().Count());
            Assert.Equal(size, batch.Trainers.Select(trainer => trainer.PassportNumber).Distinct().Count());
            Assert.Equal(size * 2, batch.Sessions.Count);
            Assert.All(batch.Sessions, session =>
            {
                var client = batch.Clients[session.ClientId!.Value];
                Assert.InRange(DateOnly.FromDateTime(session.StartsAt!.Value),
                    client.SubscriptionStart!.Value, client.SubscriptionEnd!.Value);
                Assert.Equal(DateTimeKind.Unspecified, session.StartsAt.Value.Kind);
            });
            var bytes = JsonSerializer.SerializeToUtf8Bytes(batch, GenerationProtocol.JsonOptions);
            Assert.True(bytes.Length <= GenerationProtocol.MaxMessageBytes);
            var restored = JsonSerializer.Deserialize<GeneratedDataBatch>(bytes, GenerationProtocol.JsonOptions)!;
            GeneratedDataValidator.Validate(restored);
            Assert.Equal(batch.MessageId, restored.MessageId);
            Assert.Equal(batch.Clients[0].Gender, restored.Clients[0].Gender);
        }
    }

    [Fact]
    public void SeedShouldRepeatDataButEachBatchShouldHaveItsOwnMessageId()
    {
        var first = new ClubDataGenerator(55).CreateBatch(10, new DateTime(2026, 11, 12));
        var second = new ClubDataGenerator(55).CreateBatch(10, new DateTime(2026, 11, 12));
        Assert.NotEqual(first.MessageId, second.MessageId);
        Assert.Equal(JsonSerializer.Serialize(first with { MessageId = Guid.Empty }),
            JsonSerializer.Serialize(second with { MessageId = Guid.Empty }));
    }

    [Fact]
    public void GeneratorAndContractsShouldNotReferenceServerAssemblies()
    {
        var references = typeof(ClubDataGenerator).Assembly.GetReferencedAssemblies()
            .Where(assembly => assembly.Name!.StartsWith("FitnessGym.")).Select(assembly => assembly.Name);
        Assert.Equal(["FitnessGym.Contracts"], references);
        Assert.DoesNotContain(typeof(GeneratedDataBatch).Assembly.GetReferencedAssemblies(),
            assembly => assembly.Name!.StartsWith("FitnessGym."));
    }

    [Theory]
    [InlineData("empty-id")]
    [InlineData("version")]
    [InlineData("empty-list")]
    [InlineData("null-list")]
    [InlineData("null-item")]
    [InlineData("invalid-dto")]
    [InlineData("missing-reference")]
    [InlineData("timezone")]
    public void ValidatorShouldRejectInvalidData(string problem)
    {
        var batch = new ClubDataGenerator(55).CreateBatch(1, new DateTime(2026, 11, 12));
        batch = problem switch
        {
            "empty-id" => batch with { MessageId = Guid.Empty },
            "version" => batch with { Version = 2 },
            "empty-list" => batch with { Clients = [] },
            "null-list" => batch with { Trainers = null! },
            "null-item" => batch with { Specializations = [null!] },
            "invalid-dto" => batch with { Clients = [new UpsertClientDto()] },
            "missing-reference" => batch with { Sessions = [CreateSession(5, DateTimeKind.Unspecified)] },
            "timezone" => batch with { Sessions = [CreateSession(0, DateTimeKind.Utc)] },
            _ => throw new ArgumentException(problem),
        };
        Assert.Throws<ValidationException>(() => GeneratedDataValidator.Validate(batch));
    }

    private static UpsertTrainingSessionDto CreateSession(int clientId, DateTimeKind kind) => new()
    {
        ClientId = clientId,
        TrainerId = 0,
        StartsAt = new DateTime(2026, 11, 12, 12, 0, 0, kind),
        HallName = "Тестовый зал",
    };
}
