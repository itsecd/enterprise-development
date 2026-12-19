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

    /// <summary>
    /// Записи мастера на выбранную дату, упорядоченные по времени начала
    /// </summary>
    /// <param name="masterId">Идентификатор мастера</param>
    /// <param name="date">Дата</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Записи мастера за день по возрастанию времени начала</returns>
    public Task<IReadOnlyList<Appointment>> GetForMasterOnDateAsync(
        int masterId, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Наиболее популярные услуги по количеству записей
    /// </summary>
    /// <param name="top">Сколько услуг вернуть</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Услуги с числом записей по убыванию популярности</returns>
    public Task<IReadOnlyList<(Service Service, int AppointmentsCount)>> GetPopularServicesAsync(
        int top, CancellationToken cancellationToken = default);

    /// <summary>
    /// Клиенты, записавшиеся более одного раза в выбранном месяце
    /// </summary>
    /// <param name="year">Год</param>
    /// <param name="month">Месяц (1–12)</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Клиенты с числом записей по убыванию числа записей</returns>
    public Task<IReadOnlyList<(Client Client, int AppointmentsCount)>> GetRepeatClientsAsync(
        int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Клиенты, записанные к нескольким мастерам, упорядоченные по дате рождения
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Клиенты со списками мастеров, к которым они записаны</returns>
    public Task<IReadOnlyList<(Client Client, IReadOnlyList<Master> Masters)>> GetClientsWithMultipleMastersAsync(
        CancellationToken cancellationToken = default);
}
