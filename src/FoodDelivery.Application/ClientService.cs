using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с клиентами.
/// </summary>
/// <param name="clients">Репозиторий клиентов.</param>
/// <param name="orders">Репозиторий заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class ClientService(
    IRepository<Client> clients,
    IRepository<Order> orders,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список клиентов.
    /// </summary>
    public IReadOnlyList<ClientDto> GetAll()
    {
        lock (dataLock)
        {
            return clients.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает клиента по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    public ClientDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = clients.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт клиента по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    public ClientDto Create(ClientDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            clients.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет клиента с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    public void Update(int id, ClientDto dto)
    {
        lock (dataLock)
        {
            if (clients.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            clients.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет клиента с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (clients.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (orders.GetAll().Any(order => order.ClientId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            clients.Delete(id);
        }
    }

    private void Validate(ClientDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

    }

    private static ClientDto ToDto(Client entity) => new(entity.Id, entity.FullName, entity.PhoneNumber, entity.DeliveryAddress);

    private static Client ToEntity(ClientDto dto) => new() { FullName = dto.FullName, PhoneNumber = dto.PhoneNumber, DeliveryAddress = dto.DeliveryAddress };
}
