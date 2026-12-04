using FoodDelivery.Contracts.Clients;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Интерфейс сервиса управления клиентами.
/// </summary>
public interface IClientService
{
    public Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<ClientDto> CreateAsync(ClientCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task<bool> UpdateAsync(int id, ClientCreateUpdateDto dto, CancellationToken cancellationToken = default);
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}