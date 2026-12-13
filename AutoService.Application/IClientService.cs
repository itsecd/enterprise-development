using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с клиентами.</summary>
public interface IClientService : ICrudService<ClientInput, ClientInput, ClientResponse>
{
}
