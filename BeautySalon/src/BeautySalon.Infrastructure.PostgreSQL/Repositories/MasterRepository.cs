using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.PostgreSQL.Repositories;

/// <summary>
/// Репозиторий мастеров поверх PostgreSQL.
/// </summary>
internal class MasterRepository(SalonDbContext db)
    : PostgreSqlRepository<Master>(db), IMasterRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Master>> GetExperiencedAsync(
        int minExperienceYears, CancellationToken cancellationToken = default)
    {
        return await Entities.AsNoTracking()
            .Where(m => m.WorkExperience >= minExperienceYears)
            .OrderBy(m => m.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    protected override void ApplyChanges(Master current, Master updated)
    {
        current.FullName = updated.FullName;
        current.Gender = updated.Gender;
        current.PassportNumber = updated.PassportNumber;
        current.Specialization = updated.Specialization;
        current.WorkExperience = updated.WorkExperience;
    }
}
