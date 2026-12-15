using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Асинхронный прикладной сервис управления заказами.
/// </summary>
/// <param name="orderRepository">Репозиторий заказов.</param>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
/// <param name="logger">Логгер сервиса заказов.</param>
public class OrderService(
    IOrderRepository orderRepository,
    IRepository<Client, int> clientRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Dish, int> dishRepository,
    IMapper mapper,
    ILogger<OrderService> logger) : IOrderService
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

    /// <inheritdoc />
    public async Task ReceiveOrdersAsync(IList<OrderCreateUpdateDto> orders, CancellationToken ct = default)
    {
        if (orders.Count == 0)
        {
            logger.LogInformation("Получен пустой пакет заказов.");
            return;
        }

        var clients = (await clientRepository.GetAllAsync()).ToDictionary(client => client.Id);
        var restaurants = (await restaurantRepository.GetAllAsync()).ToDictionary(restaurant => restaurant.Id);
        var dishes = (await dishRepository.GetAllAsync()).ToDictionary(dish => dish.Id);

        var accepted = 0;
        var skipped = 0;

        foreach (var dto in orders)
        {
            ct.ThrowIfCancellationRequested();

            if (!TryValidateIncomingOrder(dto, clients, restaurants, dishes, out var reason))
            {
                skipped++;
                logger.LogWarning(
                    "Заказ пропущен при приёме: {Reason} (ClientId={ClientId}, RestaurantId={RestaurantId}).",
                    reason,
                    dto.ClientId,
                    dto.RestaurantId);
                continue;
            }

            var entity = mapper.Map<Order>(dto);
            entity.Client = clients[dto.ClientId];
            entity.Restaurant = restaurants[dto.RestaurantId];
            entity.Items = dto.Items
                .Select(itemDto =>
                {
                    var item = mapper.Map<OrderItem>(itemDto);
                    item.Dish = dishes[itemDto.DishId];
                    return item;
                })
                .ToList();

            await orderRepository.AddAsync(entity);
            accepted++;
        }

        logger.LogInformation(
            "Обработка пакета заказов завершена: принято {Accepted}, пропущено {Skipped} из {Total}.",
            accepted,
            skipped,
            orders.Count);
    }

    private static bool TryValidateIncomingOrder(
        OrderCreateUpdateDto dto,
        IReadOnlyDictionary<int, Client> clients,
        IReadOnlyDictionary<int, Restaurant> restaurants,
        IReadOnlyDictionary<int, Dish> dishes,
        out string reason)
    {
        if (!clients.ContainsKey(dto.ClientId))
        {
            reason = $"клиент с ID {dto.ClientId} не найден";
            return false;
        }

        if (!restaurants.ContainsKey(dto.RestaurantId))
        {
            reason = $"ресторан с ID {dto.RestaurantId} не найден";
            return false;
        }

        if (dto.CookedAt == default)
        {
            reason = "некорректная дата приготовления";
            return false;
        }

        if (dto.DeliveredAt.HasValue && dto.DeliveredAt.Value < dto.CookedAt)
        {
            reason = "время доставки раньше времени приготовления";
            return false;
        }

        if (dto.Items is null || dto.Items.Count == 0)
        {
            reason = "заказ не содержит позиций";
            return false;
        }

        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
            {
                reason = $"некорректное количество ({item.Quantity}) для блюда ID {item.DishId}";
                return false;
            }

            if (!dishes.ContainsKey(item.DishId))
            {
                reason = $"блюдо с ID {item.DishId} не найдено";
                return false;
            }
        }

        reason = string.Empty;
        return true;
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
