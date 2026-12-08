using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с позициями заказов.
/// </summary>
/// <param name="orderItems">Репозиторий позиций заказов.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="orders">Репозиторий заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class OrderItemService(
    IRepository<OrderItem> orderItems,
    IRepository<Dish> dishes,
    IRepository<Order> orders,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список позиций заказов.
    /// </summary>
    public IReadOnlyList<OrderItemDto> GetAll()
    {
        lock (dataLock)
        {
            return orderItems.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает позицию заказа по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    public OrderItemDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = orderItems.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт позицию заказа по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания позиции заказа.</param>
    public OrderItemDto Create(OrderItemDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            orderItems.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет позицию заказа с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="dto">Новые данные позиции заказа.</param>
    public void Update(int id, OrderItemDto dto)
    {
        lock (dataLock)
        {
            if (orderItems.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            orderItems.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет позицию заказа с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (orderItems.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            orderItems.Delete(id);
        }
    }

    private void Validate(OrderItemDto dto)
    {
        if (!(orders.GetById(dto.OrderId) != null && dishes.GetById(dto.DishId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static OrderItemDto ToDto(OrderItem entity) => new(entity.Id, entity.OrderId, entity.DishId, entity.Quantity, entity.UnitPrice);

    private static OrderItem ToEntity(OrderItemDto dto) => new() { OrderId = dto.OrderId, DishId = dto.DishId, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice };
}
