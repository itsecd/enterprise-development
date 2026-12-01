using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис для управления клиентами
/// </summary>
public class ClientService(
    IClientRepository repository,
    IOrderRepository orderRepository) : IClientService
{
    /// <summary>
    /// Получает всех клиентов
    /// </summary>
    /// <returns>Коллекция клиентов</returns>
    public IEnumerable<ClientDto> GetAll()
    {
        return repository.GetAll().Select(ToDto);
    }

    /// <summary>
    /// Получает клиента по идентификатору
    /// </summary>
    /// <returns>Данные клиента или null</returns>
    public ClientDto? GetById(int id)
    {
        var client = repository.GetById(id);
        return client is null ? null : ToDto(client);
    }

    /// <summary>
    /// Создаёт нового клиента
    /// </summary>
    /// <returns>Данные созданного клиента</returns>
    public ClientDto Create(CreateClientDto dto)
    {
        Validate(dto.FullName, dto.PhoneNumber, dto.DeliveryAddress);

        var client = new Client
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            DeliveryAddress = dto.DeliveryAddress
        };

        return ToDto(repository.Add(client));
    }

    /// <summary>
    /// Обновляет данные клиента
    /// </summary>
    /// <returns>true, если клиент обновлён, иначе false</returns>
    public bool Update(int id, UpdateClientDto dto)
    {
        var client = repository.GetById(id);
        if (client is null)
        {
            return false;
        }

        Validate(dto.FullName, dto.PhoneNumber, dto.DeliveryAddress);

        client.FullName = dto.FullName;
        client.PhoneNumber = dto.PhoneNumber;
        client.DeliveryAddress = dto.DeliveryAddress;

        repository.Update(client);

        return true;
    }

    /// <summary>
    /// Удаляет клиента без связанных заказов
    /// </summary>
    /// <returns>true, если клиент удалён, иначе false</returns>
    public bool Delete(int id)
    {
        var client = repository.GetById(id);
        if (client is null)
        {
            return false;
        }

        if (orderRepository.GetAll().Any(order => order.ClientId == id))
        {
            return false;
        }

        repository.Delete(client);
        return true;
    }

    /// <summary>
    /// Асинхронно получает всех клиентов
    /// </summary>
    /// <returns>Коллекция клиентов</returns>
    public async Task<List<ClientDto>> GetAllAsync()
    {
        var clients = await repository.GetAllAsync();

        return clients.Select(ToDto).ToList();
    }

    /// <summary>
    /// Асинхронно получает клиента по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>Данные клиента или null</returns>
    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await repository.GetByIdAsync(id);

        return client is null ? null : ToDto(client);
    }

    /// <summary>
    /// Асинхронно создаёт нового клиента
    /// </summary>
    /// <param name="dto">Данные нового клиента</param>
    /// <returns>Данные созданного клиента</returns>
    public async Task<ClientDto> CreateAsync(CreateClientDto dto)
    {
        Validate(dto.FullName, dto.PhoneNumber, dto.DeliveryAddress);

        var client = new Client
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            DeliveryAddress = dto.DeliveryAddress
        };

        var createdClient = await repository.AddAsync(client);

        return ToDto(createdClient);
    }

    /// <summary>
    /// Асинхронно обновляет данные клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="dto">Новые данные клиента</param>
    /// <returns>true, если клиент обновлён, иначе false</returns>
    public async Task<bool> UpdateAsync(int id, UpdateClientDto dto)
    {
        var client = await repository.GetByIdAsync(id);

        if (client is null)
        {
            return false;
        }

        Validate(dto.FullName, dto.PhoneNumber, dto.DeliveryAddress);

        client.FullName = dto.FullName;
        client.PhoneNumber = dto.PhoneNumber;
        client.DeliveryAddress = dto.DeliveryAddress;

        await repository.UpdateAsync(client);

        return true;
    }

    /// <summary>
    /// Асинхронно удаляет клиента без связанных заказов
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>true, если клиент удалён, иначе false</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var client = await repository.GetByIdAsync(id);

        if (client is null)
        {
            return false;
        }

        var orders = await orderRepository.GetAllAsync();

        if (orders.Any(order => order.ClientId == id))
        {
            return false;
        }

        await repository.DeleteAsync(client);

        return true;
    }

    private static ClientDto ToDto(Client client)
    {
        return new ClientDto(
            client.Id,
            client.FullName,
            client.PhoneNumber,
            client.DeliveryAddress);
    }

    private static void Validate(
        string fullName,
        string phoneNumber,
        string deliveryAddress)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("ФИО клиента не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException("Номер телефона не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(deliveryAddress))
        {
            throw new ArgumentException("Адрес доставки не может быть пустым");
        }
    }
}
