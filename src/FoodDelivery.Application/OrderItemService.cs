using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с позициями заказов.
/// </summary>
/// <param name="orderItems">Репозиторий позиций заказов.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="orders">Репозиторий заказов.</param>
public class OrderItemService(
    IRepository<OrderItem> orderItems,
    IRepository<Dish> dishes,
    IRepository<Order> orders) : IOrderItemService
{
    /// <summary>
    /// Возвращает список позиций заказов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<OrderItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await orderItems.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает позицию заказа по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<OrderItemDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await orderItems.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт позицию заказа по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<OrderItemDto> CreateAsync(OrderItemCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await ValidateAsync(dto, cancellationToken);
        var entity = ToEntity(dto);
        var created = await orderItems.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет позицию заказа с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="dto">Новые данные позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, OrderItemCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await orderItems.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        await ValidateAsync(dto, cancellationToken);
        if (!await orderItems.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет позицию заказа с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await orderItems.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (!await orderItems.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private async Task ValidateAsync(OrderItemCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await orders.AnyAsync(entity => entity.Id == dto.OrderId, cancellationToken)
            || !await dishes.AnyAsync(entity => entity.Id == dto.DishId, cancellationToken))
            throw new ArgumentException("Связанная сущность не найдена.");
    }

    private static OrderItemDto ToDto(OrderItem entity) => new(entity.Id, entity.OrderId, entity.DishId, entity.Quantity, entity.UnitPrice);

    private static OrderItem ToEntity(OrderItemCreateUpdateDto dto) => new() { OrderId = dto.OrderId, DishId = dto.DishId, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice };
}
