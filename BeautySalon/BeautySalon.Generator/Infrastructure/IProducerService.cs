using BeautySalon.Application.Contracts.Appointments;

namespace BeautySalon.Generator.Infrastructure;

/// <summary>
/// Интерфейс службы для отправки контрактов через брокер сообщений
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет пачку контрактов записей
    /// </summary>
    /// <param name="batch">Пачка контрактов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task SendAsync(IList<AppointmentCreateUpdateDto> batch, CancellationToken cancellationToken);
}
