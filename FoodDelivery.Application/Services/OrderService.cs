using FoodDelivery.Application.Abstractions;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Domain;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Прикладной сервис управления заказами.
/// </summary>
/// <param name="orderRepository">Репозиторий заказов.</param>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public class OrderService(
    IOrderRepository orderRepository,
    IRepository<Client, int> clientRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Dish, int> dishRepository,
    IMapper mapper) : IOrderService
{
    /// <inheritdoc />
    public OrderDto Create(OrderCreateUpdateDto dto)
    {
        ValidateOrderDto(dto);

        var orderId = orderRepository.GenerateNextId();
        var (client, restaurant, items) = ResolveReferences(orderId, dto);

        var entity = mapper.Map<Order>(dto);
        entity.Id = orderId;
        entity.Client = client;
        entity.Restaurant = restaurant;
        entity.Items = items;

        var created = orderRepository.Add(entity);
        return mapper.Map<OrderDto>(created);
    }

    /// <inheritdoc />
    public OrderDto Get(int id)
    {
        var entity = orderRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        return mapper.Map<OrderDto>(entity);
    }

    /// <inheritdoc />
    public IReadOnlyList<OrderDto> GetAll()
    {
        var entities = orderRepository.GetAll();
        return mapper.Map<List<OrderDto>>(entities);
    }

    /// <inheritdoc />
    public OrderDto Update(int id, OrderCreateUpdateDto dto)
    {
        var existing = orderRepository.GetById(id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        ValidateOrderDto(dto);

        var (client, restaurant, items) = ResolveReferences(id, dto);

        mapper.Map(dto, existing);
        existing.Id = id;
        existing.Client = client;
        existing.Restaurant = restaurant;
        existing.Items = items;

        var updated = orderRepository.Update(id, existing)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        return mapper.Map<OrderDto>(updated);
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        if (orderRepository.GetById(id) is null)
        {
            throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");
        }

        orderRepository.Delete(id);
    }

    private static void ValidateOrderDto(OrderCreateUpdateDto dto)
    {
        if (dto.Items is null || dto.Items.Count == 0)
        {
            throw new ArgumentException("Заказ должен содержать хотя бы одну позицию.", nameof(dto));
        }

        if (dto.DeliveredAt.HasValue && dto.DeliveredAt.Value < dto.CookedAt)
        {
            throw new ArgumentException(
                "Время доставки не может быть раньше времени приготовления заказа.",
                nameof(dto));
        }
    }

    private (Client Client, Restaurant Restaurant, List<OrderItem> Items) ResolveReferences(
        int orderId,
        OrderCreateUpdateDto dto)
    {
        var client = clientRepository.GetById(dto.ClientId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.ClientId} не найден.");

        var restaurant = restaurantRepository.GetById(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден.");

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            var dish = dishRepository.GetById(itemDto.DishId)
                ?? throw new KeyNotFoundException($"Блюдо с идентификатором {itemDto.DishId} не найдено.");

            var item = mapper.Map<OrderItem>(itemDto);
            item.Id = orderRepository.GenerateNextOrderItemId();
            item.OrderId = orderId;
            item.Dish = dish;
            items.Add(item);
        }

        return (client, restaurant, items);
    }
}
