using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.SqlServer.Repositories;

public sealed class AppointmentRepository(SalonDbContext context)
    : SqlRepository<Appointment>(context), IAppointmentRepository
{
    protected override IQueryable<Appointment> ReadQuery => base.ReadQuery
        .Include(item => item.Customer)
        .Include(item => item.Specialist)
        .Include(item => item.Service);

    public override Task<Appointment> AddAsync(
        Appointment entity, CancellationToken cancellationToken = default)
    {
        return AddAsync(ToDetails(entity), cancellationToken);
    }

    public override Task<bool> UpdateAsync(Appointment entity, CancellationToken cancellationToken = default)
    {
        return UpdateAsync(entity.Id, ToDetails(entity), cancellationToken);
    }

    public Task<Appointment> AddAsync(AppointmentDetails details, CancellationToken cancellationToken = default)
    {
        return Context.SaveScheduleChangeAsync(async () =>
        {
            var entity = await ResolveAsync(details, 0, cancellationToken);
            return await base.AddAsync(entity, cancellationToken);
        }, cancellationToken);
    }

    public Task<bool> AddGeneratedAsync(Guid messageId, AppointmentDetails details, CancellationToken cancellationToken = default)
    {
        return Context.SaveScheduleChangeAsync(async () =>
        {
            if (await Context.ProcessedAppointmentMessages.FindAsync([messageId], cancellationToken) is not null)
            {
                return false;
            }

            var entity = await ResolveAsync(details, 0, cancellationToken);
            Context.ProcessedAppointmentMessages.Add(new ProcessedAppointmentMessage { Id = messageId });
            await base.AddAsync(entity, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public Task<bool> UpdateAsync(int id, AppointmentDetails details, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        return Context.SaveScheduleChangeAsync(async () =>
        {
            var current = await Entities.FindAsync([id], cancellationToken);
            if (current is null)
            {
                return false;
            }

            var entity = await ResolveAsync(details, id, cancellationToken);
            Context.Entry(current).CurrentValues.SetValues(entity);
            current.Customer = entity.Customer;
            current.Specialist = entity.Specialist;
            current.Service = entity.Service;

            await SaveAsync(cancellationToken);
            return true;
        }, cancellationToken);
    }

    private async Task<Appointment> ResolveAsync(
        AppointmentDetails details, int id, CancellationToken cancellationToken)
    {
        var customer = await Context.Customers.FindAsync([details.CustomerId], cancellationToken)
            ?? throw new KeyNotFoundException("Посетитель не найден");
        var specialist = await Context.Specialists.FindAsync([details.SpecialistId], cancellationToken)
            ?? throw new KeyNotFoundException("Специалист не найден");
        var service = await Context.Services.FindAsync([details.ServiceId], cancellationToken)
            ?? throw new KeyNotFoundException("Услуга не найдена");

        var start = details.Start;
        var duration = service.DurationMinutes;
        if (start == DateTime.MinValue || duration <= 0 || start > DateTime.MaxValue.AddMinutes(-duration))
        {
            throw new ArgumentException("Дата или длительность услуги указана некорректно");
        }

        var end = start.AddMinutes(duration);
        var hasConflict = await Entities.AnyAsync(item =>
            item.Id != id &&
            (EF.Property<int>(item, "SpecialistId") == details.SpecialistId ||
             EF.Property<int>(item, "CustomerId") == details.CustomerId) &&
            item.AppointmentDateTime < end &&
            item.AppointmentDateTime.AddMinutes(item.Service.DurationMinutes) > start,
            cancellationToken);

        if (hasConflict)
        {
            throw new AppointmentConflictException();
        }

        return new Appointment
        {
            Id = id,
            Customer = customer,
            Specialist = specialist,
            Service = service,
            AppointmentDateTime = start,
            IsRegularCustomer = details.IsRegularCustomer
        };
    }

    public async Task<IReadOnlyList<Appointment>> GetByCustomerAsync(
        int customerId, CancellationToken cancellationToken = default)
    {
        return await ReadQuery.Where(item => EF.Property<int>(item, "CustomerId") == customerId)
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetBySpecialistAsync(
        int specialistId, CancellationToken cancellationToken = default)
    {
        return await ReadQuery.Where(item => EF.Property<int>(item, "SpecialistId") == specialistId)
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetByServiceAsync(
        int serviceId, CancellationToken cancellationToken = default)
    {
        return await ReadQuery.Where(item => EF.Property<int>(item, "ServiceId") == serviceId)
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ScheduleWindow>> GetScheduleAsync(
        int specialistId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await Entities
            .Where(item => EF.Property<int>(item, "SpecialistId") == specialistId &&
                item.AppointmentDateTime < to &&
                item.AppointmentDateTime.AddMinutes(item.Service.DurationMinutes) > from)
            .OrderBy(item => item.AppointmentDateTime)
            .ThenBy(item => item.Id)
            .Select(item => new ScheduleWindow(
                item.AppointmentDateTime,
                item.AppointmentDateTime.AddMinutes(item.Service.DurationMinutes)))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ServicePopularity>> GetPopularServicesAsync(
        int limit, CancellationToken cancellationToken = default)
    {
        return await Entities
            .GroupBy(item => new { ServiceId = EF.Property<int>(item, "ServiceId"), item.Service.Name })
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.ServiceId)
            .Take(limit)
            .Select(group => new ServicePopularity(group.Key.ServiceId, group.Key.Name, group.Count()))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountRepeatAppointmentsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        // Первый визит вычитается только если он входит в отчётный период
        return Entities
            .Where(item => item.AppointmentDateTime < to)
            .GroupBy(item => EF.Property<int>(item, "CustomerId"))
            .Select(group => group.Count(item => item.AppointmentDateTime >= from)
                - (group.Min(item => item.AppointmentDateTime) >= from ? 1 : 0))
            .SumAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetCustomersWithMultipleSpecialistsAsync(
        CancellationToken cancellationToken = default)
    {
        var customerIds = Entities
            .GroupBy(item => EF.Property<int>(item, "CustomerId"))
            .Where(group => group.Min(item => EF.Property<int>(item, "SpecialistId"))
                != group.Max(item => EF.Property<int>(item, "SpecialistId")))
            .Select(group => group.Key);

        return await Context.Customers.AsNoTracking()
            .Where(customer => customerIds.Contains(customer.Id))
            .OrderBy(customer => customer.DateOfBirth)
            .ThenBy(customer => customer.Id)
            .ToListAsync(cancellationToken);
    }

    private static AppointmentDetails ToDetails(Appointment entity)
    {
        return new AppointmentDetails(entity.Customer.Id, entity.Specialist.Id, entity.Service.Id,
            entity.AppointmentDateTime, entity.IsRegularCustomer);
    }
}
