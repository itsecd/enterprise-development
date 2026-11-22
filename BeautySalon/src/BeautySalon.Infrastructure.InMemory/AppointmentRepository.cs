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

    /// <inheritdoc />
    public Task<IReadOnlyList<Appointment>> GetForMasterOnDateAsync(
        int masterId, DateOnly date, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Appointment>>([.. dataStore.Appointments
            .Where(a => a.Master.Id == masterId && DateOnly.FromDateTime(a.DateTime) == date)
            .OrderBy(a => a.DateTime)]);

    /// <inheritdoc />
    public Task<IReadOnlyList<(Service Service, int AppointmentsCount)>> GetPopularServicesAsync(
        int top, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<(Service, int)>>([.. dataStore.Appointments
            .GroupBy(a => a.Service.Id)
            .Select(g => (g.First().Service, g.Count()))
            .OrderByDescending(x => x.Item2)
            .ThenBy(x => x.Item1.Id)
            .Take(top)]);

    /// <inheritdoc />
    public Task<IReadOnlyList<(Client Client, int AppointmentsCount)>> GetRepeatClientsAsync(
        int year, int month, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<(Client, int)>>([.. dataStore.Appointments
            .Where(a => a.DateTime.Year == year && a.DateTime.Month == month)
            .GroupBy(a => a.Client.Id)
            .Where(g => g.Count() > 1)
            .Select(g => (g.First().Client, g.Count()))
            .OrderByDescending(x => x.Item2)]);

    /// <inheritdoc />
    public Task<IReadOnlyList<(Client Client, IReadOnlyList<Master> Masters)>> GetClientsWithMultipleMastersAsync(
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<(Client, IReadOnlyList<Master>)>>([.. dataStore.Appointments
            .GroupBy(a => a.Client.Id)
            .Where(g => g.Select(a => a.Master.Id).Distinct().Count() >= 2)
            .Select(g => (
                g.First().Client,
                (IReadOnlyList<Master>)[.. g.Select(a => a.Master).DistinctBy(m => m.Id).OrderBy(m => m.Id)]))
            .OrderBy(x => x.Item1.BirthDate)]);
}
