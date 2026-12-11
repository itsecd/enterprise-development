namespace VetClinic.Domain.Interfaces;

/// <summary>
/// Хранилище отметок об обработанных контрактах
/// </summary>
public interface IProcessedContractRepository
{
    public Task<bool> ExistsAsync(Guid externalId, CancellationToken cancellationToken = default);

    public Task AddAsync(Guid externalId, DateTime processedAt, CancellationToken cancellationToken = default);
}
