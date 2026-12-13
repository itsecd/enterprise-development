namespace AutoService.Domain;

/// <summary>Частота вида работ в заказах.</summary>
/// <param name="WorkType">Вид работ.</param>
/// <param name="OrderCount">Количество заказов с этим видом работ.</param>
public sealed record FrequentWorkTypeCount(WorkType WorkType, int OrderCount);
