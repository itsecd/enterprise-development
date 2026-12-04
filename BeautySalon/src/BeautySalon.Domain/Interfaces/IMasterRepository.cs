using BeautySalon.Domain.Entities;

namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Репозиторий мастеров
/// </summary>
public interface IMasterRepository : IRepository<Master>
{
    /// <summary>
    /// Мастера со стажем не менее указанного
    /// </summary>
    /// <param name="minExperienceYears">Минимальный стаж в годах</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Мастера, упорядоченные по идентификатору</returns>
    public Task<IReadOnlyList<Master>> GetExperiencedAsync(
        int minExperienceYears, CancellationToken cancellationToken = default);
}
