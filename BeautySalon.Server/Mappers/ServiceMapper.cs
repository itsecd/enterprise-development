using BeautySalon.Contracts.Services;
using BeautySalon.Domain.Entities;

namespace BeautySalon.Server.Mappers;

/// <summary>
/// Класс для маппинга доменной сущности в DTO ответа.
/// </summary>
public static class ServiceMapper
{
    /// <summary>
    /// Метод для маппинга доменной сущности в DTO ответа.
    /// </summary>
    /// <param name="service">Сущность услуги.</param>
    /// <returns></returns>
    public static ServiceResponse MapToResponse(Service service) => new()
    {
        Id = service.Id,
        Name = service.Name,
        Category = service.Category,
        Cost = service.Cost,
        Duration = service.Duration
    };
}