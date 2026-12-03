namespace FoodDelivery.Application.Contracts.Clients;

/// <summary>
/// Контракт сервиса управления клиентами.
/// </summary>
public interface IClientService : IApplicationService<ClientDto, ClientCreateUpdateDto, int>
{
}
