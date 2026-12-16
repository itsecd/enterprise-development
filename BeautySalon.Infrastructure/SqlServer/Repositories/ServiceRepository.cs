using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.SqlServer.Repositories;

public sealed class ServiceRepository(SalonDbContext context)
    : SqlRepository<Service>(context), IServiceRepository
{
    public override Task<bool> UpdateAsync(
        Service entity, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entity.Id);

        return Context.SaveScheduleChangeAsync(async () =>
        {
            var current = await Entities.FindAsync([entity.Id], cancellationToken);
            if (current is null)
            {
                return false;
            }

            if (current.DurationMinutes != entity.DurationMinutes &&
                await Context.Appointments.AnyAsync(item => EF.Property<int>(item, "ServiceId") == entity.Id, cancellationToken))
            {
                throw new InvalidOperationException("Нельзя менять длительность услуги с существующими записями");
            }

            Context.Entry(current).CurrentValues.SetValues(entity);
            await SaveAsync(cancellationToken);
            return true;
        }, cancellationToken);
    }
}
