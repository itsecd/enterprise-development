namespace BeautySalon.Application.Contracts.Appointments;

/// <summary>
/// Интерфейс службы для записей
/// </summary>
public interface IAppointmentService : IApplicationService<AppointmentDto, AppointmentCreateUpdateDto, int>
{
    /// <summary>
    /// Принимает и сохраняет пачку сгенерированных записей
    /// </summary>
    /// <param name="appointments">Пачка контрактов записей</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Количество сохранённых записей</returns>
    public Task<int> ReceiveAppointments(IList<AppointmentCreateUpdateDto> appointments, CancellationToken cancellationToken);
}
