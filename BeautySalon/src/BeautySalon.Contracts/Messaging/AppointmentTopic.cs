namespace BeautySalon.Contracts.Messaging;

/// <summary>
/// Настройки потока записей на приём.
/// </summary>
public static class AppointmentTopic
{
    /// <summary>
    /// Название топика Kafka.
    /// </summary>
    public const string Name = "beautysalon.appointments";
}
