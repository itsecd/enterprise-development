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
    public Task<bool> HasAppointmentsForClientAsync(int clientId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Client.Id == clientId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForMasterAsync(int masterId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Master.Id == masterId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForServiceAsync(int serviceId, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(a => a.Service.Id == serviceId, cancellationToken);

    /// <inheritdoc />
    protected override void ApplyChanges(Appointment current, Appointment updated)
    {
        current.Client = updated.Client;
        current.Master = updated.Master;
        current.Service = updated.Service;
        current.DateTime = updated.DateTime;
        current.IsRegularClient = updated.IsRegularClient;
    }
}
