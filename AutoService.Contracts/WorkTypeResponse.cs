namespace AutoService.Contracts;

/// <summary>Карточка вида работ.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="Name">Название вида работ.</param>
/// <param name="Category">Категория работ.</param>
/// <param name="Cost">Стоимость в рублях.</param>
/// <param name="DurationMinutes">Продолжительность в минутах.</param>
public sealed record WorkTypeResponse(int Id, string Name, SpecializationCode Category, decimal Cost, int DurationMinutes);
