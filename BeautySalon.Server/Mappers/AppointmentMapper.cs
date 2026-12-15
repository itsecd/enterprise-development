using BeautySalon.Contracts.Appointments;
using BeautySalon.Domain.Entities;

namespace BeautySalon.Server.Mappers;

/// <summary>
/// Метод для маппинга доменной сущности в DTO ответа.
/// </summary>
public static class AppointmentMapper
{
    /// <summary>
    /// Метод для маппинга доменной сущности в DTO ответа.
    /// </summary>
    /// <param name="appointment">Сущность записи.</param>
    /// <returns></returns>
    public static AppointmentResponse ToResponse(Appointment appointment) => new()
    {
        Id = appointment.Id,
        StartTime = appointment.StartTime,
        IsRegularClient = appointment.IsRegularClient,
        ClientId = appointment.ClientId,
        MasterId = appointment.MasterId,
        ServiceId = appointment.ServiceId
    };
}