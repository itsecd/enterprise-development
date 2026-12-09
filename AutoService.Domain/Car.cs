namespace AutoService.Domain;

/// <summary>Автомобиль клиента автосервиса.</summary>
public class Car
{
    /// <summary>Уникальный идентификатор автомобиля.</summary>
    public required int Id { get; init; }

    /// <summary>Идентификатор клиента, которому принадлежит автомобиль.</summary>
    public required int ClientId { get; init; }

    /// <summary>Государственный регистрационный номер.</summary>
    public required string GovNumber { get; set; }

    /// <summary>Марка автомобиля.</summary>
    public required string Brand { get; set; }

    /// <summary>Модель автомобиля.</summary>
    public required string Model { get; set; }

    /// <summary>Год выпуска.</summary>
    public required int Year { get; set; }
}
