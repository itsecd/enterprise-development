namespace FitnessClub.Shared.Enums;

/// <summary>
/// Что именно у нас занимает бронь
/// </summary>
public enum BookingConflict
{
    /// <summary>
    /// Зал занят
    /// </summary>
    Hall,
    /// <summary>
    /// У тренера уже есть занятие
    /// </summary>
    Trainer,
    /// <summary>
    /// У клиента уже есть занятие
    /// </summary>
    Client
}
