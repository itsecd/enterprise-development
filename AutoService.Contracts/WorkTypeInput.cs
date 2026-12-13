using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts;

/// <summary>Данные для создания или обновления вида работ.</summary>
public sealed record WorkTypeInput
{
    /// <summary>Название вида работ.</summary>
    [Required, StringLength(150)]
    public required string Name { get; init; }

    /// <summary>Категория работ.</summary>
    [EnumDataType(typeof(SpecializationCode))]
    public SpecializationCode Category { get; init; }

    /// <summary>Стоимость в рублях.</summary>
    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Cost { get; init; }

    /// <summary>Продолжительность в минутах.</summary>
    [Range(1, 1439)]
    public int DurationMinutes { get; init; }
}
