namespace AutoService.Domain;

/// <summary>Клиент автосервиса и принадлежащие ему автомобили.</summary>
public class Client
{
    /// <summary>Уникальный идентификатор клиента.</summary>
    public required int Id { get; init; }

    /// <summary>Фамилия, имя и отчество клиента.</summary>
    public required string FullName { get; set; }

    /// <summary>Контактный телефон, если клиент его указал.</summary>
    public string? Phone { get; set; }

    /// <summary>Автомобили клиента.</summary>
    public IReadOnlyList<Car> Cars { get; set; } = [];
}
