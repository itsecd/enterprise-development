using FitnessGym.Contracts.Interfaces;
using FitnessGym.Generator;
using FitnessGym.Tests.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessGym.Tests.Generation;

public class GeneratedDataImportTests
{
    [Fact(SkipUnless = nameof(PostgreSqlDatabase.IsConfigured), SkipType = typeof(PostgreSqlDatabase),
        Skip = "Для PostgreSQL задайте FITNESSGYM_TEST_CONNECTION_STRING.")]
    public async Task ImportShouldRemapReferencesAndDeduplicateConcurrentDeliveries()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync();
        await using var services = GenerationTestServices.Create(database.ConnectionString);
        var batch = new ClubDataGenerator(55).CreateBatch(3, new DateTime(2026, 11, 12));
        var token = TestContext.Current.CancellationToken;
        await using var first = services.CreateAsyncScope();
        await using var second = services.CreateAsyncScope();
        var results = await Task.WhenAll(
            first.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token),
            second.ServiceProvider.GetRequiredService<IGeneratedDataImporter>().ImportAsync(batch, token));
        Assert.Single(results, imported => imported);
        Assert.Single(results, imported => !imported);

        await using var context = database.CreateContext();
        Assert.Equal(15, await context.Clients.CountAsync(token));
        Assert.Equal(15, await context.Trainers.CountAsync(token));
        Assert.Equal(13, await context.Specializations.CountAsync(token));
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
            Assert.True(actual.Trainer.SpecializationId >= 100);
            Assert.Equal(batch.Clients[expected.ClientId!.Value].PassportNumber, actual.Client.PassportNumber);
            Assert.Equal(trainer.PassportNumber, actual.Trainer.PassportNumber);
            Assert.Equal(batch.Specializations[trainer.SpecializationId!.Value].Name, actual.Trainer.Specialization.Name);
            Assert.Equal(expected.StartsAt, actual.StartsAt);
            Assert.Equal(expected.EndsAt, actual.EndsAt);
        }
    }

    [Fact(SkipUnless = nameof(PostgreSqlDatabase.IsConfigured), SkipType = typeof(PostgreSqlDatabase),
        Skip = "Для PostgreSQL задайте FITNESSGYM_TEST_CONNECTION_STRING.")]
    public async Task DatabaseFailureShouldRollBackWholeBatchAndAllowRetry()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync();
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
