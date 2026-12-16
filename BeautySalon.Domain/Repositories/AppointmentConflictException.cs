namespace BeautySalon.Domain.Repositories;

/// <summary>
/// Время уже занято
/// </summary>
public sealed class AppointmentConflictException
    : InvalidOperationException
{
    /// <summary>
    /// Создать ошибку для занятого времени
    /// </summary>
    public AppointmentConflictException() : base("Посетитель или специалист занят в выбранное время")
    {
    }
}
