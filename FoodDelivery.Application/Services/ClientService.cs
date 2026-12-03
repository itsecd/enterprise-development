using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис управления клиентами.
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
    public ClientDto Create(ClientCreateUpdateDto dto)
    {
        var entity = mapper.Map<Client>(dto);
        entity.Id = clientRepository.GenerateNextId();

        var created = clientRepository.Add(entity);
        return mapper.Map<ClientDto>(created);
    }

    /// <inheritdoc />
    public ClientDto Get(int id)
    {
        var entity = clientRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");

        return mapper.Map<ClientDto>(entity);
    }

    /// <inheritdoc />
    public IReadOnlyList<ClientDto> GetAll()
    {
        var entities = clientRepository.GetAll();
        return mapper.Map<List<ClientDto>>(entities);
    }

    /// <inheritdoc />
    public ClientDto Update(int id, ClientCreateUpdateDto dto)
    {
        var existing = clientRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");

        mapper.Map(dto, existing);
        existing.Id = id;

        var updated = clientRepository.Update(id, existing)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");

        return mapper.Map<ClientDto>(updated);
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        if (clientRepository.GetById(id) is null)
        {
            throw new KeyNotFoundException($"Клиент с идентификатором {id} не найден.");
        }

        if (orderRepository.GetAll().Any(order => order.ClientId == id))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить клиента с идентификатором {id}, так как у него есть существующие заказы.");
        }

        clientRepository.Delete(id);
    }
}
