using System.ComponentModel.DataAnnotations;
using Vet.Contracts.Dtos;

namespace Vet.Client.Models;

/// <summary>Данные формы приёма</summary>
public sealed class AppointmentFormModel
{
    private readonly Guid _eventId = Guid.NewGuid();

    /// <summary>Идентификатор питомца</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите питомца")]
    public int PetId { get; set; }

    /// <summary>Идентификатор ветеринара</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите ветеринара")]
    public int VeterinarianId { get; set; }

    /// <summary>Дата и время приёма</summary>
    [Required(ErrorMessage = "Укажите дату и время приёма")]
    public DateTime? AppointmentDateTime { get; set; }
        = DateTime.Today.AddDays(1).AddHours(9);

    /// <summary>Номер кабинета</summary>
    [Range(1, 9999, ErrorMessage = "Укажите кабинет от 1 до 9999")]
    public int RoomNumber { get; set; } = 1;

    /// <summary>Признак повторного приёма</summary>
    public bool IsRepeat { get; set; }

    /// <summary>Преобразует проверенные данные формы в контракт</summary>
    /// <returns>Данные для сохранения приёма</returns>
    public AppointmentCreateUpdateDto ToDto() => new(
        PetId, VeterinarianId, AppointmentDateTime!.Value, RoomNumber, IsRepeat)
    {
        EventId = _eventId
    };
}
