namespace FitnessClub.Domain;

/// <summary>
/// Часы клуба для расписания занятий и календарных дат.
/// </summary>
public sealed class ClubTimeProvider : TimeProvider
{
    /// <summary>
    /// Идентификатор часового пояса фитнес-клуба.
    /// </summary>
    public const string TimeZoneId = "Europe/Samara";

    /// <inheritdoc />
    public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
}
