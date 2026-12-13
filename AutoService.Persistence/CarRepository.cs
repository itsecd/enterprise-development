using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class CarRepository(AutoServiceDbContext db) : EfRepository<Car>(db), ICarRepository
{
    public async Task<IReadOnlyList<Car>> ListByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return await Entities.AsNoTracking().Where(car => car.ClientId == clientId)
            .OrderBy(car => car.Id).ToListAsync(cancellationToken);
    }
}
