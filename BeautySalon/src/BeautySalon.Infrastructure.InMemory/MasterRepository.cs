using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Infrastructure.InMemory;

/// <summary>
/// In-memory репозиторий мастеров
/// </summary>
public class MasterRepository(BeautySalonDataStore dataStore)
    : InMemoryRepository<Master>(dataStore.Masters), IMasterRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<Master>> GetExperiencedAsync(
        int minExperienceYears, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Master>>([.. dataStore.Masters
            .Where(m => m.WorkExperience >= minExperienceYears)
            .OrderBy(m => m.Id)]);
}
