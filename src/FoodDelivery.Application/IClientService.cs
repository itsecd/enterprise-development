using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<ClientDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ClientDto> CreateAsync(ClientCreateUpdateDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, ClientCreateUpdateDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
