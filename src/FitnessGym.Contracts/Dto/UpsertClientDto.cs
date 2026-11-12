using System.ComponentModel.DataAnnotations;
using FitnessGym.Contracts.Validation;
using FitnessGym.Contracts.Enums;

namespace FitnessGym.Contracts.Dto;

/// <summary>
/// DTO клиента фитнес-клуба: данные для создания и обновления.
/// </summary>
public class UpsertClientDto : IValidatableObject
{
    /// <summary>
    /// Номер паспорта.
    /// </summary>
    [Required(ErrorMessage = "Не указан номер паспорта")]
    [MaxLength(TextLimits.PassportNumber, ErrorMessage = "Максимальная длина поля — {1} символов")]
    public string PassportNumber { get; init; } = string.Empty;

    /// <summary>
    /// ФИО.
    /// </summary>
    [Required(ErrorMessage = "Не указано ФИО")]
    [MaxLength(TextLimits.FullName, ErrorMessage = "Максимальная длина поля — {1} символов")]
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Пол.
    /// </summary>
    [Required(ErrorMessage = "Не указан пол")]
    [EnumDataType(typeof(Gender), ErrorMessage = "Некорректное значение пола")]
    public Gender? Gender { get; init; }

    /// <summary>
    /// Дата рождения.
    /// </summary>
    [Required(ErrorMessage = "Не указана дата рождения")]
    public DateOnly? BirthDate { get; init; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    [Required(ErrorMessage = "Не указан телефон")]
    [Phone(ErrorMessage = "Некорректный номер телефона")]
    [MaxLength(TextLimits.Phone, ErrorMessage = "Максимальная длина поля — {1} символов")]
    public string Phone { get; init; } = string.Empty;

    /// <summary>
    /// Дата начала абонемента.
    /// </summary>
    [Required(ErrorMessage = "Не указана дата начала абонемента")]
    public DateOnly? SubscriptionStart { get; init; }

    /// <summary>
    /// Дата окончания абонемента.
    /// </summary>
    [Required(ErrorMessage = "Не указана дата окончания абонемента")]
    public DateOnly? SubscriptionEnd { get; init; }

    /// <inheritdoc/>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SubscriptionEnd < SubscriptionStart)
        {
            yield return new ValidationResult(
                "Дата окончания абонемента не может быть раньше даты начала.",
                [nameof(SubscriptionEnd)]);
        }
    }
}
