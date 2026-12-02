using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с позициями заказов.</summary>
public class OrderItemService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<OrderItemDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.OrderItems.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public OrderItemDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.OrderItems.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public OrderItemDto Create(OrderItemDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.OrderItems.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, OrderItemDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.OrderItems.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.OrderItems.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.OrderItems.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            repository.OrderItems.Delete(id);
        }
    }

    private void Validate(OrderItemDto dto)
    {
        if (!(repository.Orders.GetById(dto.OrderId) != null && repository.Dishes.GetById(dto.DishId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static OrderItemDto ToDto(OrderItem entity) => new(entity.Id, entity.OrderId, entity.DishId, entity.Quantity, entity.UnitPrice);

    private static OrderItem ToEntity(OrderItemDto dto) => new() { OrderId = dto.OrderId, DishId = dto.DishId, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice };
}
