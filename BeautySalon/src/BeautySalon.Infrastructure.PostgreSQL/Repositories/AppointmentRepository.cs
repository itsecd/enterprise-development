using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.PostgreSQL.Repositories;

/// <summary>
/// Репозиторий записей на приём поверх PostgreSQL.
/// </summary>
internal class AppointmentRepository(SalonDbContext db)
    : PostgreSqlRepository<Appointment>(db), IAppointmentRepository
{
    /// <inheritdoc />
    public override async Task<Appointment> AddAsync(
        Appointment entity,
        CancellationToken cancellationToken = default)
    {
        var clientId = entity.Client.Id;
        var masterId = entity.Master.Id;
        var serviceId = entity.Service.Id;

        // Не присоединяем граф связанных сущностей: при TPC это может привести
        // к конфликту отслеживания Client и Master с одинаковыми идентификаторами.
        entity.Client = null!;
        entity.Master = null!;
        entity.Service = null!;
        Database.Entry(entity).Property("client_id").CurrentValue = clientId;
        Database.Entry(entity).Property("master_id").CurrentValue = masterId;
        Database.Entry(entity).Property("service_id").CurrentValue = serviceId;

        Entities.Add(entity);
        await Database.SaveChangesAsync(cancellationToken);
        Database.Entry(entity).State = EntityState.Detached;

        return await GetByIdAsync(entity.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Не удалось прочитать созданную запись {entity.Id}.");
    }

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForClientAsync(int clientId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Client.Id == clientId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForMasterAsync(int masterId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Master.Id == masterId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForServiceAsync(int serviceId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Service.Id == serviceId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Appointment>> GetForMasterOnDateAsync(
        int masterId, DateOnly date, CancellationToken cancellationToken = default)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var nextDay = date.AddDays(1).ToDateTime(TimeOnly.MinValue);

        return await Entities.AsNoTracking()
            .Where(a => a.Master.Id == masterId && a.DateTime >= dayStart && a.DateTime < nextDay)
            .OrderBy(a => a.DateTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<(Service Service, int AppointmentsCount)>> GetPopularServicesAsync(
        int top, CancellationToken cancellationToken = default)
    {
        var leaders = await Entities
            .GroupBy(a => a.Service.Id)
            .Select(g => new { ServiceId = g.Key, AppointmentsCount = g.Count() })
            .OrderByDescending(x => x.AppointmentsCount)
            .ThenBy(x => x.ServiceId)
            .Take(top)
            .ToListAsync(cancellationToken);

        var serviceIds = leaders.Select(x => x.ServiceId).ToArray();
        var services = await Database.Services
            .Where(s => serviceIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        return [.. leaders.Select(x => (services[x.ServiceId], x.AppointmentsCount))];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<(Client Client, int AppointmentsCount)>> GetRepeatClientsAsync(
        int year, int month, CancellationToken cancellationToken = default)
    {
        var leaders = await Entities
            .Where(a => a.DateTime.Year == year && a.DateTime.Month == month)
            .GroupBy(a => a.Client.Id)
            .Where(g => g.Count() > 1)
            .Select(g => new { ClientId = g.Key, AppointmentsCount = g.Count() })
            .OrderByDescending(x => x.AppointmentsCount)
            .ToListAsync(cancellationToken);

        var clientIds = leaders.Select(x => x.ClientId).ToArray();
        var clients = await Database.Clients
            .Where(c => clientIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        return [.. leaders.Select(x => (clients[x.ClientId], x.AppointmentsCount))];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<(Client Client, IReadOnlyList<Master> Masters)>> GetClientsWithMultipleMastersAsync(
        CancellationToken cancellationToken = default)
    {
        var clientIds = await Entities
            .GroupBy(a => a.Client.Id)
            .Where(g => g.Select(a => a.Master.Id).Distinct().Count() >= 2)
            .Select(g => g.Key)
            .ToListAsync(cancellationToken);

        var appointments = await Entities.AsNoTracking()
            .Where(a => clientIds.Contains(a.Client.Id))
            .OrderBy(a => a.Client.Id)
            .ToListAsync(cancellationToken);

        return [.. appointments
            .GroupBy(a => a.Client.Id)
            .Select(g => (
                g.First().Client,
                (IReadOnlyList<Master>)[.. g.Select(a => a.Master).DistinctBy(m => m.Id).OrderBy(m => m.Id)]))
            .OrderBy(x => x.Client.BirthDate)];
    }

    /// <inheritdoc />
    protected override void ApplyChanges(Appointment current, Appointment updated)
    {
        // Связи переносим через внешние ключи, а не через навигации: подстановка отсоединённых
        // сущностей в отслеживаемую запись приводит к конфликту трекинга при сохранении
        Database.Entry(current).Property("client_id").CurrentValue = updated.Client.Id;
        Database.Entry(current).Property("master_id").CurrentValue = updated.Master.Id;
        Database.Entry(current).Property("service_id").CurrentValue = updated.Service.Id;
        current.DateTime = updated.DateTime;
        current.IsRegularClient = updated.IsRegularClient;
    }
}
