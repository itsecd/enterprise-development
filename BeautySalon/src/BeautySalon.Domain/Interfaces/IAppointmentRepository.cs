using BeautySalon.Domain.Entities;

namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Репозиторий записей клиентов на приём
/// </summary>
public interface IAppointmentRepository : IRepository<Appointment>
{
    /// <summary>
    /// Проверяет, есть ли у клиента записи на приём
    /// </summary>
    /// <param name="clientId">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns><c>true</c>, если хотя бы одна запись есть</returns>
    public Task<bool> HasAppointmentsForClientAsync(int clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, есть ли у мастера записи на приём
    /// </summary>
    /// <param name="masterId">Идентификатор мастера</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns><c>true</c>, если хотя бы одна запись есть</returns>
    public Task<bool> HasAppointmentsForMasterAsync(int masterId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, есть ли записи на приём по услуге
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns><c>true</c>, если хотя бы одна запись есть</returns>
    public Task<bool> HasAppointmentsForServiceAsync(int serviceId, CancellationToken cancellationToken = default);
}
