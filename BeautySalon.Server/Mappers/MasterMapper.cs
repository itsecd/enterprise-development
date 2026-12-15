using BeautySalon.Contracts.Masters;
using BeautySalon.Shared.Enums;
using BeautySalon.Domain.Entities;

namespace BeautySalon.Server.Mappers;

/// <summary>
/// Класс для маппинга доменной сущности в DTO ответа.
/// </summary>
public static class MasterMapper
{
    /// <summary>
    /// Метод для маппинга доменной сущности в DTO ответа.
    /// </summary>
    /// <param name="master">Сущность мастера.</param>
    /// <returns></returns>
    public static MasterResponse MapToResponse(Master master) => new()
    {
        Id = master.Id,
        FullName = master.FullName,
        Gender = (Gender)master.Gender,
        PassportNumber = master.PassportNumber,
        Specialization = master.Specialization,
        ExperienceYears = master.ExperienceYears
    };
}