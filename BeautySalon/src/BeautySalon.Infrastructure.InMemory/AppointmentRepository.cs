using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Infrastructure.InMemory;

/// <summary>
/// In-memory репозиторий записей на приём
/// </summary>
public class AppointmentRepository(BeautySalonDataStore dataStore)
    : InMemoryRepository<Appointment>(dataStore.Appointments), IAppointmentRepository
{
    /// <inheritdoc />
    public Task<bool> HasAppointmentsForClientAsync(int clientId, CancellationToken cancellationToken = default) =>
        Task.FromResult(dataStore.Appointments.Any(a => a.Client.Id == clientId));

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForMasterAsync(int masterId, CancellationToken cancellationToken = default) =>
        Task.FromResult(dataStore.Appointments.Any(a => a.Master.Id == masterId));

    /// <inheritdoc />
    public Task<bool> HasAppointmentsForServiceAsync(int serviceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(dataStore.Appointments.Any(a => a.Service.Id == serviceId));
}
