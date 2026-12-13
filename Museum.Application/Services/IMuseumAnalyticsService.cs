using Museum.Contracts;

namespace Museum.Application.Services;

/// <summary>
/// Предоставляет аналитические запросы по данным музея.
/// </summary>
public interface IMuseumAnalyticsService
{
    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    Task<IReadOnlyList<ExhibitionVisitorsResponse>> GetTopExhibitionsAsync();

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    Task<IReadOnlyList<TourParticipantsResponse>> GetMinParticipantToursAsync();

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    Task<IReadOnlyList<ThemeAttendanceResponse>> GetAttendanceByThemeAsync(DateOnly periodStart, DateOnly periodEnd);

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="hallNumber">Номер зала.</param>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    Task<IReadOnlyList<HallTourResponse>> GetToursInHallAsync(int hallNumber, DateOnly periodStart, DateOnly periodEnd);

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    Task<IReadOnlyList<TourVisitorResponse>?> GetTourVisitorsAsync(int tourId);

}
