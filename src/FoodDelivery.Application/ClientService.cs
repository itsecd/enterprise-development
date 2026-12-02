using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с клиентами.</summary>
public class ClientService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<ClientDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.Clients.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public ClientDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.Clients.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public ClientDto Create(ClientDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.Clients.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, ClientDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Clients.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.Clients.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Clients.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (repository.Orders.GetAll().Any(order => order.ClientId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            repository.Clients.Delete(id);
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
