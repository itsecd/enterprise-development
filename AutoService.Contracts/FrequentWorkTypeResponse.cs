namespace AutoService.Contracts;

/// <summary>Вид работ и число заказов, в которых он встречается.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="Name">Название вида работ.</param>
/// <param name="Category">Категория работ.</param>
/// <param name="Cost">Стоимость в рублях.</param>
/// <param name="DurationMinutes">Продолжительность в минутах.</param>
/// <param name="OrderCount">Количество заказов.</param>
public sealed record FrequentWorkTypeResponse(
    int Id, string Name, SpecializationCode Category, decimal Cost, int DurationMinutes, int OrderCount);
