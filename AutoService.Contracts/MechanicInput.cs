using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts;

/// <summary>Данные для создания или обновления механика.</summary>
public sealed record MechanicInput
{
    /// <summary>Серия и номер паспорта.</summary>
    [Required, StringLength(32)]
    public required string PassportNumber { get; init; }

    /// <summary>Фамилия, имя и отчество.</summary>
    [Required, StringLength(150)]
    public required string FullName { get; init; }

    /// <summary>Специализация механика.</summary>
    [EnumDataType(typeof(SpecializationCode))]
    public SpecializationCode Specialization { get; init; }

    /// <summary>Стаж в годах.</summary>
    [Range(0, 80)]
    public int Experience { get; init; }
}
