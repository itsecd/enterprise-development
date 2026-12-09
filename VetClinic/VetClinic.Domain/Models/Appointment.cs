namespace VetClinic.Domain.Models;

/// <summary>
/// Запись питомца на прием к ветеринару
/// </summary>
public class Appointment
{
    /// <summary>
    /// Идентификатор записи
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Дата и время приема
    /// </summary>
    public DateTime AppointmentDateTime { get; set; }

    /// <summary>
    /// Номер кабинета
    /// </summary>
    public required string OfficeNumber { get; set; }

    /// <summary>
    /// Повторный (true) или первичный (false) приём
    /// </summary>
    public bool IsRepeat { get; set; }

    /// <summary>
    /// Питомец, записанный на прием
    /// </summary>
    public Pet? Pet { get; set; }

    /// <summary>
    /// Врач, который ведет прием
    /// </summary>
    public Veterinarian? Veterinarian { get; set; }
}