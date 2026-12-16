using BeautySalon.Contracts.Clients;
using BeautySalon.Shared.Enums;
using BeautySalon.Domain.Entities;

namespace BeautySalon.Server.Mappers;

/// <summary>
/// Класс для маппинга доменной сущности в DTO ответа.
/// </summary>
public static class ClientMapper
{
    /// <summary>
    /// Метод для маппинга доменной сущности в DTO ответа.
    /// </summary>
    /// <param name="client">Сущность клиента.</param>
    /// <returns></returns>
    public static ClientResponse MapToResponse(Client client) => new()
    {
        Id = client.Id,
        FullName = client.FullName,
        Gender = (Gender)client.Gender,
        BirthDate = client.BirthDate,
        Phone = client.Phone
    };
}