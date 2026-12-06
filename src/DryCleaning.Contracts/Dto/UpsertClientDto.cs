using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dto;

/// <summary>
/// DTO клиента химчистки: данные для создания и обновления
/// </summary>
public class UpsertClientDto
{
    /// <summary>
    /// ФИО
    /// </summary>
    [Required(ErrorMessage = "Не указано ФИО")]
    [MaxLength(150, ErrorMessage = "ФИО не должно превышать 150 символов")]
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Номер телефона
    /// </summary>
    [Required(ErrorMessage = "Не указан телефон")]
    [Phone(ErrorMessage = "Некорректный номер телефона")]
    [MaxLength(30, ErrorMessage = "Номер телефона не должен превышать 30 символов")]
    public string Phone { get; init; } = string.Empty;
}