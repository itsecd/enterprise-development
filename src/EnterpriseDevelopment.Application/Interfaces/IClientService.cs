using EnterpriseDevelopment.Contracts.DTOs.Clients;

namespace EnterpriseDevelopment.Application.Interfaces;

/// <summary>
/// Интерфейс сервиса для работы с клиентами
/// </summary>
public interface IClientService
    : IAsyncCrudService<ClientDto, CreateClientDto, UpdateClientDto>
{
}
