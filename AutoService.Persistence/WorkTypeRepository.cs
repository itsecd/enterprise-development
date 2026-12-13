using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class WorkTypeRepository(AutoServiceDbContext db) : EfRepository<WorkType>(db), IWorkTypeRepository
{
    public async Task<IReadOnlyList<WorkType>> FindManyAsync(int[] ids, CancellationToken cancellationToken)
    {
        return await Entities.Where(workType => ids.Contains(workType.Id)).ToListAsync(cancellationToken);
    }
}
