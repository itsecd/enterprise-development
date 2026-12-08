using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления заказами.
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
    public async Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto)
    {
        ValidateOrderDto(dto);

        var (client, restaurant, items) = await ResolveReferencesAsync(dto);

        var entity = mapper.Map<Order>(dto);
        entity.Client = client;
        entity.Restaurant = restaurant;
        entity.Items = items;

        var created = await orderRepository.AddAsync(entity);
        return mapper.Map<OrderDto>(created);
    }

    /// <inheritdoc />
    public async Task<OrderDto> GetAsync(int id)
    {
        var entity = await orderRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        return mapper.Map<OrderDto>(entity);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync()
    {
        var entities = await orderRepository.GetAllAsync();
        return mapper.Map<List<OrderDto>>(entities);
    }

    /// <inheritdoc />
    public async Task<OrderDto> UpdateAsync(int id, OrderCreateUpdateDto dto)
    {
        var existing = await orderRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");

        ValidateOrderDto(dto);

        var (client, restaurant, items) = await ResolveReferencesAsync(dto);

        mapper.Map(dto, existing);
        existing.Id = id;
        existing.Client = client;
        existing.Restaurant = restaurant;
        existing.Items = items;

        var updated = await orderRepository.UpdateAsync(id, existing);
        return mapper.Map<OrderDto>(updated);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        if (await orderRepository.GetByIdAsync(id) is null)
        {
            throw new KeyNotFoundException($"Заказ с идентификатором {id} не найден.");
        }

        await orderRepository.DeleteAsync(id);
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

    private async Task<(Client Client, Restaurant Restaurant, List<OrderItem> Items)> ResolveReferencesAsync(
        OrderCreateUpdateDto dto)
    {
        var client = await clientRepository.GetByIdAsync(dto.ClientId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.ClientId} не найден.");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден.");

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            var dish = await dishRepository.GetByIdAsync(itemDto.DishId)
                ?? throw new KeyNotFoundException($"Блюдо с идентификатором {itemDto.DishId} не найдено.");

            var item = mapper.Map<OrderItem>(itemDto);
            item.Dish = dish;
            items.Add(item);
        }

        return (client, restaurant, items);
    }
}
