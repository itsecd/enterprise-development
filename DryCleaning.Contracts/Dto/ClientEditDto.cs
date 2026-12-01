using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dto;

/// <summary>Данные для создания или изменения клиента.</summary>
public class ClientEditDto
{
    /// <summary>ФИО клиента.</summary>
    [Required, MaxLength(100)]
    public required string FullName { get; set; }

    /// <summary>Контактный телефон клиента.</summary>
    [Required, MaxLength(20), Phone]
    public required string PhoneNumber { get; set; }
}
