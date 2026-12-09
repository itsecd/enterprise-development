namespace AutoService.Domain;

/// <summary>Вид работ из каталога автосервиса.</summary>
public class WorkType
{
    /// <summary>Уникальный идентификатор вида работ.</summary>
    public required int Id { get; init; }

    /// <summary>Название вида работ.</summary>
    public required string Name { get; set; }

    /// <summary>Категория работ, соответствующая специализации механика.</summary>
    public required Specialization Category { get; set; }

    /// <summary>Стоимость работ в рублях.</summary>
    public required decimal Cost { get; set; }

    /// <summary>Нормативная продолжительность работ.</summary>
    public required TimeSpan Duration { get; set; }
}
