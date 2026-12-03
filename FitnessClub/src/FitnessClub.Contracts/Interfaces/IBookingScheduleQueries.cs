using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Shared.Enums;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>
/// Поиск пересекающихся бронирований
/// </summary>
public interface IBookingScheduleQueries
{
    /// <summary>
    /// Возвращает конфликт с залом, тренером или клиентом в порядке приоритета
    /// </summary>
    public Task<BookingConflict?> FindConflictAsync(
        BookingEditDto candidate,
        int? excludingBookingId,
        CancellationToken cancellationToken);
}