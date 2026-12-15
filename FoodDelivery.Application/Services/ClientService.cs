using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления клиентами.
/// </summary>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="orderRepository">Репозиторий заказов для проверки ссылочной целостности.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class ClientService(
    IRepository<Client, int> clientRepository,
    IOrderRepository orderRepository,
    IMapper mapper) : IClientService
{
    /// <inheritdoc />
    public async Task<ClientDto> CreateAsync(ClientCreateUpdateDto dto)
    {
        var entity = mapper.Map<Client>(dto);
        var created = await clientRepository.AddAsync(entity);
        return mapper.Map<ClientDto>(created);
    }

    /// <inheritdoc />
    public async Task<ClientDto> GetAsync(int id)
    {
        var entity = await clientRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");

        return mapper.Map<ClientDto>(entity);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync()
    {
        var entities = await clientRepository.GetAllAsync();
        return mapper.Map<List<ClientDto>>(entities);
    }

    /// <inheritdoc />
    public async Task<ClientDto> UpdateAsync(int id, ClientCreateUpdateDto dto)
    {
        var existing = await clientRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = await clientRepository.UpdateAsync(id, existing);
        return mapper.Map<ClientDto>(updated);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        if (await clientRepository.GetByIdAsync(id) is null)
        {
            throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");
        }

        var orders = await orderRepository.GetAllAsync();
        if (orders.Any(order => order.ClientId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить клиента с идентификатором {id}, так как у него есть существующие заказы.");
        }

        await clientRepository.DeleteAsync(id);
    }
}
