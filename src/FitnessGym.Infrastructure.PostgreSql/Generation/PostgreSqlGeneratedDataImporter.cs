using FitnessGym.Application.Services;
using FitnessGym.Contracts.Dto;
using FitnessGym.Contracts.Generation;
using FitnessGym.Contracts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.PostgreSql.Generation;

/// <summary>
/// Импорт через существующие сервисы с общей транзакцией и защитой от повторной доставки.
/// </summary>
public sealed class PostgreSqlGeneratedDataImporter(
    FitnessGymDbContext context,
    IClientService clients,
    ITrainerService trainers,
    ITrainingSessionService sessions) : IGeneratedDataImporter
{
    public async Task<bool> ImportAsync(GeneratedDataBatch batch, CancellationToken cancellationToken = default)
    {
        GeneratedDataValidator.Validate(batch);
        // Aspire включает повторы EF Core: повторяем всю транзакцию, а не отдельный INSERT.
        return await context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            context.ChangeTracker.Clear();
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            // Уникальный ключ защищает в том числе от двух параллельных получателей.
            var inserted = await context.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "ProcessedGenerationBatches" ("Id", "ProcessedAt")
                VALUES ({batch.MessageId}, {DateTime.UtcNow})
                ON CONFLICT ("Id") DO NOTHING
                """, cancellationToken);
            if (inserted == 0)
            {
                return false;
            }

            var specializationIds = new List<int>();
            foreach (var dto in batch.Specializations)
            {
                cancellationToken.ThrowIfCancellationRequested();
                // Название справочника уникально. ON CONFLICT учитывает и параллельный импорт.
                await context.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO "Specializations" ("Name") VALUES ({dto.Name})
                    ON CONFLICT ("Name") DO NOTHING
                    """, cancellationToken);
                specializationIds.Add(await context.Specializations
                    .Where(specialization => specialization.Name == dto.Name)
                    .Select(specialization => specialization.Id).SingleAsync(cancellationToken));
            }
            var clientIds = new List<int>();
            foreach (var dto in batch.Clients)
            {
                cancellationToken.ThrowIfCancellationRequested();
                clientIds.Add((await clients.AddClientAsync(dto)).Id);
            }
            var trainerIds = new List<int>();
            foreach (var dto in batch.Trainers)
            {
                cancellationToken.ThrowIfCancellationRequested();
                trainerIds.Add((await trainers.AddTrainerAsync(new UpsertTrainerDto
                {
                    PassportNumber = dto.PassportNumber,
                    FullName = dto.FullName,
                    Gender = dto.Gender,
                    BirthDate = dto.BirthDate,
                    SpecializationId = specializationIds[dto.SpecializationId!.Value],
                    ExperienceYears = dto.ExperienceYears,
                })).Id);
            }
            foreach (var dto in batch.Sessions)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await sessions.AddSessionAsync(new UpsertTrainingSessionDto
                {
                    ClientId = clientIds[dto.ClientId!.Value],
                    TrainerId = trainerIds[dto.TrainerId!.Value],
                    StartsAt = dto.StartsAt,
                    EndsAt = dto.EndsAt,
                    HallName = dto.HallName,
                    IsTrial = dto.IsTrial,
                });
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        });
    }
}
