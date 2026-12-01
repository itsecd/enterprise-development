using FitnessGym.Contracts.Interfaces;
using FitnessGym.Domain.Exceptions;
using FitnessGym.Generator;
using FitnessGym.Tests.PostgreSql;
using FitnessGym.Tests.Integration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessGym.Tests.Generation;

[Collection("Aspire")]
[Trait("Category", "Integration")]
public class GeneratedDataImportTests(AspireFixture fixture)
{
    [Fact]
    public async Task ImportShouldRemapReferencesAndDeduplicateConcurrentDeliveries()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        await using var services = GenerationTestServices.Create(database.ConnectionString);
        var batch = new ClubDataGenerator(55).CreateBatch(3, new DateTime(2026, 11, 12));
        var token = TestContext.Current.CancellationToken;
        await using var context = database.CreateContext();
        var existingNames = await context.Specializations.Select(item => item.Name).ToListAsync(token);
        await using var first = services.CreateAsyncScope();
        await using var second = services.CreateAsyncScope();
        var results = await Task.WhenAll(
            first.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token),
            second.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token));
        Assert.Single(results, imported => imported);
        Assert.Single(results, imported => !imported);

        Assert.Equal(15, await context.Clients.CountAsync(token));
        Assert.Equal(15, await context.Trainers.CountAsync(token));
        Assert.Equal(existingNames.Union(batch.Specializations.Select(item => item.Name)).Count(),
            await context.Specializations.CountAsync(token));
        Assert.Equal(32, await context.Sessions.CountAsync(token));
        Assert.Equal(batch.MessageId, (await context.ProcessedGenerationBatches.SingleAsync(token)).Id);
        var sessions = await context.Sessions.Include(session => session.Client)
            .Include(session => session.Trainer).ThenInclude(trainer => trainer.Specialization)
            .Where(session => session.Id >= 100).OrderBy(session => session.Id).ToListAsync(token);
        for (var index = 0; index < batch.Sessions.Count; index++)
        {
            var expected = batch.Sessions[index];
            var actual = sessions[index];
            var trainer = batch.Trainers[expected.TrainerId!.Value];
            Assert.True(actual.ClientId >= 100);
            Assert.True(actual.TrainerId >= 100);
            Assert.True(actual.Trainer.SpecializationId >= 0);
            Assert.Equal(batch.Clients[expected.ClientId!.Value].PassportNumber, actual.Client.PassportNumber);
            Assert.Equal(trainer.PassportNumber, actual.Trainer.PassportNumber);
            Assert.Equal(batch.Specializations[trainer.SpecializationId!.Value].Name, actual.Trainer.Specialization.Name);
            Assert.Equal(expected.StartsAt, actual.StartsAt);
            Assert.Equal(expected.EndsAt, actual.EndsAt);
        }
    }

    [Fact]
    public async Task ReusedPassportInNewMessageShouldRollBackWithoutChangingExistingData()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        await using var services = GenerationTestServices.Create(database.ConnectionString);
        var token = TestContext.Current.CancellationToken;
        var batch = new ClubDataGenerator(55).CreateBatch(2, new DateTime(2026, 11, 12));
        await using (var first = services.CreateAsyncScope())
        {
            Assert.True(await first.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token));
        }
        var conflicting = batch with { MessageId = Guid.NewGuid() };
        await using (var second = services.CreateAsyncScope())
        {
            await Assert.ThrowsAsync<EntityConflictException>(() => second.ServiceProvider
                .GetRequiredService<IGeneratedDataImporter>().ImportAsync(conflicting, token));
        }
        await using var context = database.CreateContext();
        Assert.Equal(14, await context.Clients.CountAsync(token));
        Assert.Equal(14, await context.Trainers.CountAsync(token));
        Assert.Equal(30, await context.Sessions.CountAsync(token));
        Assert.Equal(batch.MessageId, (await context.ProcessedGenerationBatches.SingleAsync(token)).Id);
    }

    [Fact]
    public async Task DatabaseFailureShouldRollBackWholeBatchAndAllowRetry()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        await using var services = GenerationTestServices.Create(database.ConnectionString);
        await using var context = database.CreateContext();
        var token = TestContext.Current.CancellationToken;
        await context.Database.ExecuteSqlRawAsync("""
            ALTER TABLE "TrainingSessions" ADD CONSTRAINT "RejectGeneratedTestData" CHECK ("Id" < 100)
            """, token);
        var batch = new ClubDataGenerator(55).CreateBatch(2, new DateTime(2026, 11, 12));
        await using (var failed = services.CreateAsyncScope())
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => failed.ServiceProvider
                .GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token));
        }
        Assert.Equal(12, await context.Clients.CountAsync(token));
        Assert.Equal(12, await context.Trainers.CountAsync(token));
        Assert.Equal(10, await context.Specializations.CountAsync(token));
        Assert.Equal(26, await context.Sessions.CountAsync(token));
        Assert.Empty(await context.ProcessedGenerationBatches.ToListAsync(token));
        await context.Database.ExecuteSqlRawAsync("""
            ALTER TABLE "TrainingSessions" DROP CONSTRAINT "RejectGeneratedTestData"
            """, token);
        await using var retry = services.CreateAsyncScope();
        Assert.True(await retry.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token));
        Assert.Equal(14, await context.Clients.CountAsync(token));
        Assert.Equal(30, await context.Sessions.CountAsync(token));
    }
}
