using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с клиентами.
/// </summary>
/// <param name="clients">Репозиторий клиентов.</param>
/// <param name="orders">Репозиторий заказов.</param>
public class ClientService(
    IRepository<Client> clients,
    IRepository<Order> orders) : IClientService
{
    /// <summary>
    /// Возвращает список клиентов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await clients.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает клиента по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<ClientDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await clients.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт клиента по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<ClientDto> CreateAsync(ClientCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        Validate(dto);
        var entity = ToEntity(dto);
        var created = await clients.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет клиента с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, ClientCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await clients.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        Validate(dto);
        if (!await clients.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет клиента с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await clients.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (await orders.AnyAsync(order => order.ClientId == id, cancellationToken))
            throw new EntityConflictException("На сущность есть ссылки.");

        if (!await clients.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private static void Validate(ClientCreateUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");
    }

    private static ClientDto ToDto(Client entity) => new(entity.Id, entity.FullName, entity.PhoneNumber, entity.DeliveryAddress);

    private static Client ToEntity(ClientCreateUpdateDto dto) => new() { FullName = dto.FullName, PhoneNumber = dto.PhoneNumber, DeliveryAddress = dto.DeliveryAddress };
}
