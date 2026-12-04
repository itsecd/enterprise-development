using Salon.Contracts.Dtos;

namespace Salon.Generator.Messaging;

/// <summary>
/// Отправитель сгенерированных записей на сервер
/// </summary>
public interface IAppointmentProducer
{
    /// <summary>
    /// Отправляет пачку записей
    /// </summary>
    /// <param name="batch">Пачка записей</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public Task SendAsync(IList<CreateAppointmentDto> batch, CancellationToken cancellationToken);
}
