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
    TimeProvider clock)
{
    /// <summary>
    /// Получить всех клиентов.
    /// </summary>
    /// <returns>Список всех клиентов.</returns>
    public IReadOnlyList<ClientDto> GetAll() => [.. repository.Query().Select(ToDto)];

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Данные клиента или null если клиент не найден.</returns>
    public ClientDto? GetById(int id)
    {
        var client = repository.GetById(id);
        return client is null ? null : ToDto(client);
    }

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <returns>Список клиентов с просроченными абонементами.</returns>
    public IReadOnlyList<ClientDto> GetExpiredSubscriptions()
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

        return [.. repository.Query()
            .Where(client => client.SubscriptionEndDate < today)
            .OrderBy(client => client.FullName)
            .Select(ToDto)];
    }

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    /// <returns>Созданный клиент.</returns>
    public ClientDto Create(CreateClientDto dto)
    {
        Validate(dto);

        var client = ToEntity(dto);
        return ToDto(repository.Add(client));
    }

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <returns>true если клиент успешно обновлён, иначе false.</returns>
    public bool Update(int id, CreateClientDto dto)
    {
        Validate(dto);

        return repository.Update(id, ToEntity(dto));
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>true если клиент удалён, иначе false.</returns>
    public bool Delete(int id) => repository.Delete(id);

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
