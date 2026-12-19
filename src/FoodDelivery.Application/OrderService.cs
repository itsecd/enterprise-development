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
public class OrderService(
    IRepository<Order> orders,
    IRepository<Client> clients,
    IRepository<Restaurant> restaurants,
    IRepository<OrderItem> orderItems) : IOrderService
{
    /// <summary>
    /// Возвращает список заказов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await orders.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает заказ по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await orders.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт заказ по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await ValidateAsync(dto, cancellationToken);
        var entity = ToEntity(dto);
        var created = await orders.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет заказ с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="dto">Новые данные заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, OrderCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await orders.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        await ValidateAsync(dto, cancellationToken);
        if (!await orders.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет заказ с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await orders.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (await orderItems.AnyAsync(item => item.OrderId == id, cancellationToken))
            throw new EntityConflictException("На сущность есть ссылки.");

        if (!await orders.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private async Task ValidateAsync(OrderCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await clients.AnyAsync(entity => entity.Id == dto.ClientId, cancellationToken)
            || !await restaurants.AnyAsync(entity => entity.Id == dto.RestaurantId, cancellationToken))
            throw new ArgumentException("Связанная сущность не найдена.");
    }

    private static OrderDto ToDto(Order entity) => new(entity.Id, entity.ClientId, entity.RestaurantId, entity.CreatedAt, entity.DeliveredAt, entity.TotalAmount);

    private static Order ToEntity(OrderCreateUpdateDto dto) => new()
    {
        ClientId = dto.ClientId,
        RestaurantId = dto.RestaurantId,
        CreatedAt = dto.CreatedAt.ToUniversalTime(),
        DeliveredAt = dto.DeliveredAt.ToUniversalTime(),
        TotalAmount = dto.TotalAmount
    };
}
