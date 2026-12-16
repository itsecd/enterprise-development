namespace BeautySalon.Contracts.Appointments;

/// <summary>
/// Запись от генератора
/// </summary>
public sealed record GeneratedAppointment(Guid MessageId, SaveAppointmentRequest Appointment)
{
    /// <summary>
    /// Поток записей
    /// </summary>
    public const string StreamName = "BEAUTY_SALON";

    /// <summary>
    /// Тема сообщений
    /// </summary>
    public const string Subject = "beauty-salon.appointments.generated";

    /// <summary>
    /// Имя потребителя
    /// </summary>
    public const string ConsumerName = "beauty-salon-api";
}
