using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts;

/// <summary>Данные для создания или обновления клиента.</summary>
public sealed record ClientInput
{
    /// <summary>Фамилия, имя и отчество.</summary>
    [Required, StringLength(150)]
    public required string FullName { get; init; }

    /// <summary>Контактный телефон, если он указан.</summary>
    [StringLength(32)]
    public string? Phone { get; init; }
}
