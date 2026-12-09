namespace AutoService.Domain;

/// <summary>Механик, выполняющий работы по заказам.</summary>
public class Mechanic
{
    /// <summary>Уникальный идентификатор механика.</summary>
    public required int Id { get; init; }

    /// <summary>Серия и номер паспорта.</summary>
    public required string PassportNumber { get; set; }

    /// <summary>Фамилия, имя и отчество механика.</summary>
    public required string FullName { get; set; }

    /// <summary>Основная специализация механика.</summary>
    public required Specialization Specialization { get; set; }

    /// <summary>Стаж работы в полных годах.</summary>
    public required int Experience { get; set; }
}
