using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с заказами.</summary>
public class OrderService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<OrderDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.Orders.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public OrderDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.Orders.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public OrderDto Create(OrderDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.Orders.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, OrderDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Orders.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.Orders.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Orders.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (repository.OrderItems.GetAll().Any(item => item.OrderId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            repository.Orders.Delete(id);
        }
    }

    private void Validate(OrderDto dto)
    {
        if (!(repository.Clients.GetById(dto.ClientId) != null && repository.Restaurants.GetById(dto.RestaurantId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static OrderDto ToDto(Order entity) => new(entity.Id, entity.ClientId, entity.RestaurantId, entity.CreatedAt, entity.DeliveredAt, entity.TotalAmount);

    private static Order ToEntity(OrderDto dto) => new() { ClientId = dto.ClientId, RestaurantId = dto.RestaurantId, CreatedAt = dto.CreatedAt, DeliveredAt = dto.DeliveredAt, TotalAmount = dto.TotalAmount };
}
