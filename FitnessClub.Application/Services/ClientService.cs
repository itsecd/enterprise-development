using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dtos.Clients;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Application.Services;

/// <summary>
/// Сервис для работы с клиентами фитнес-клуба.
/// </summary>
/// <param name="repository">Репозиторий для работы с клиентами.</param>
/// <param name="clock">Часы фитнес-клуба.</param>
public class ClientService(
    IRepository<Client> repository,
    TimeProvider clock) : IClientService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.QueryAsync(clients => clients.Select(client => ToDto(client)), cancellationToken);

    /// <inheritdoc />
    public async Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await repository.GetByIdAsync(id, cancellationToken);
        return client is null ? null : ToDto(client);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ClientDto>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        return repository.QueryAsync(clients => clients
            .Where(client => client.SubscriptionEndDate < today)
            .OrderBy(client => client.FullName)
            .Select(client => ToDto(client)), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var client = ToEntity(dto);
        return ToDto(await repository.AddAsync(client, cancellationToken));
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(int id, CreateClientDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        return repository.UpdateAsync(id, ToEntity(dto), cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

    /// <summary>
    /// Проверить корректность данных клиента.
    /// </summary>
    /// <param name="dto">Данные клиента для проверки.</param>
    private void Validate(CreateClientDto dto)
    {
        if (dto.BirthDate == default || dto.BirthDate >= DateOnly.FromDateTime(clock.GetLocalNow().DateTime))
        {
            throw new ValidationException(
                "Некорректная дата рождения.");
        }

        if (dto.SubscriptionStartDate == default ||
            dto.SubscriptionEndDate == default ||
            dto.SubscriptionStartDate > dto.SubscriptionEndDate)
        {
            throw new ValidationException(
                "Некорректные даты абонемента.");
        }
    }

    /// <summary>
    /// Преобразовать DTO в сущность.
    /// </summary>
    /// <param name="dto">Данные клиента.</param>
    /// <returns>Сущность клиента.</returns>
    private static Client ToEntity(CreateClientDto dto) => new()
    {
        PassportNumber = dto.PassportNumber,
        FullName = dto.FullName,
        Gender = dto.Gender,
        BirthDate = dto.BirthDate,
        PhoneNumber = dto.PhoneNumber,
        SubscriptionStartDate = dto.SubscriptionStartDate,
        SubscriptionEndDate = dto.SubscriptionEndDate
    };

    /// <summary>
    /// Преобразовать сущность в DTO.
    /// </summary>
    /// <param name="client">Сущность клиента.</param>
    /// <returns>DTO клиента.</returns>
    private static ClientDto ToDto(Client client) => new(
        client.Id,
        client.PassportNumber,
        client.FullName,
        client.Gender,
        client.BirthDate,
        client.PhoneNumber,
        client.SubscriptionStartDate,
        client.SubscriptionEndDate);
}
