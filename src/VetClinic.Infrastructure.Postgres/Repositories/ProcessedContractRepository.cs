using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.Postgres.Repositories;

public sealed class ProcessedContractRepository(VetClinicDbContext db) : IProcessedContractRepository
{
    public Task<bool> ExistsAsync(Guid externalId, CancellationToken cancellationToken = default)
    {
        return db.ProcessedContracts.AnyAsync(contract => contract.ExternalId == externalId, cancellationToken);
    }

    public async Task AddAsync(Guid externalId, DateTime processedAt, CancellationToken cancellationToken = default)
    {
        db.ProcessedContracts.Add(new ProcessedContract
        {
            ExternalId = externalId,
            ProcessedAt = processedAt
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
