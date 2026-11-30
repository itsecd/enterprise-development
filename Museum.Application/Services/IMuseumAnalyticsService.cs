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
    IReadOnlyList<ExhibitionVisitorsResponse> GetTopExhibitions();

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    IReadOnlyList<TourParticipantsResponse> GetMinParticipantTours();

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    IReadOnlyList<ThemeAttendanceResponse> GetAttendanceByTheme(DateOnly periodStart, DateOnly periodEnd);

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="hallNumber">Номер зала.</param>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    IReadOnlyList<HallTourResponse> GetToursInHall(int hallNumber, DateOnly periodStart, DateOnly periodEnd);

    /// <summary>
    /// Выполняет аналитический запрос к данным музея.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    IReadOnlyList<TourVisitorResponse>? GetTourVisitors(int tourId);

}
