using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с заказами.
/// </summary>
/// <param name="orders">Репозиторий заказов.</param>
/// <param name="clients">Репозиторий клиентов.</param>
/// <param name="restaurants">Репозиторий ресторанов.</param>
/// <param name="orderItems">Репозиторий позиций заказов.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class OrderService(
    IRepository<Order> orders,
    IRepository<Client> clients,
    IRepository<Restaurant> restaurants,
    IRepository<OrderItem> orderItems,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список заказов.
    /// </summary>
    public IReadOnlyList<OrderDto> GetAll()
    {
        lock (dataLock)
        {
            return orders.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает заказ по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    public OrderDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = orders.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт заказ по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания заказа.</param>
    public OrderDto Create(OrderDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            orders.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет заказ с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="dto">Новые данные заказа.</param>
    public void Update(int id, OrderDto dto)
    {
        lock (dataLock)
        {
            if (orders.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            orders.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет заказ с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (orders.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (orderItems.GetAll().Any(item => item.OrderId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            orders.Delete(id);
        }
    }

    private void Validate(OrderDto dto)
    {
        if (!(clients.GetById(dto.ClientId) != null && restaurants.GetById(dto.RestaurantId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static OrderDto ToDto(Order entity) => new(entity.Id, entity.ClientId, entity.RestaurantId, entity.CreatedAt, entity.DeliveredAt, entity.TotalAmount);

    private static Order ToEntity(OrderDto dto) => new() { ClientId = dto.ClientId, RestaurantId = dto.RestaurantId, CreatedAt = dto.CreatedAt, DeliveredAt = dto.DeliveredAt, TotalAmount = dto.TotalAmount };
}
