using Microsoft.Extensions.Logging;
using FoodDelivery.Contracts.Clients;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис для управления клиентами.
/// </summary>
public class ClientService(IRepository<Client> clientRepo, ILogger<ClientService> logger) : IClientService
{
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clients = await clientRepo.GetAllAsync(cancellationToken);
        return [.. clients.Select(MapToDto)];
    }

    public async Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await clientRepo.GetByIdAsync(id, cancellationToken);
        return client is null ? null : MapToDto(client);
    }

    public async Task<ClientDto> CreateAsync(ClientCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Client
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            DeliveryAddress = dto.DeliveryAddress
        };
        var created = await clientRepo.CreateAsync(entity, cancellationToken);
        logger.LogInformation("Создан клиент с Id = {Id}", created.Id);
        return MapToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, ClientCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await clientRepo.GetByIdAsync(id, cancellationToken);
        if (existing is null) return false;

        existing.FullName = dto.FullName;
        existing.Phone = dto.Phone;
        existing.DeliveryAddress = dto.DeliveryAddress;
        var result = await clientRepo.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Обновлён клиент с Id = {Id}", id);
        return result;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await clientRepo.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Удалён клиент с Id = {Id}", id);
    }

    private static ClientDto MapToDto(Client c) =>
        new(c.Id, c.FullName, c.Phone, c.DeliveryAddress);
}