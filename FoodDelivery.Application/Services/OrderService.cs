using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления заказами.
/// </summary>
/// <param name="orderRepository">Репозиторий заказов.</param>
/// <param name="customerRepository">Репозиторий клиентов.</param>
/// <param name="restaurantRepository">Репозиторий ресторанов.</param>
/// <param name="dishRepository">Репозиторий блюд.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class OrderService(
    IOrderRepository orderRepository,
    ICustomerRepository customerRepository,
    IRestaurantRepository restaurantRepository,
    IDishRepository dishRepository,
    IMapper mapper) : IOrderService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<OrderDto>> GetAll(CancellationToken ct = default)
    {
        var orders = await orderRepository.GetAllAsync(ct);
        return orders.Select(mapper.Map<OrderDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Get(int id, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Create(OrderCreateUpdateDto dto, CancellationToken ct = default)
    {
        var (customer, restaurant, items) = await ResolveAndValidateAsync(dto, ct);

        var order = mapper.Map<Order>(dto);
        order.Customer = customer;
        order.Restaurant = restaurant;
        order.Items = items;

        await orderRepository.AddAsync(order, ct);
        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task<OrderDto> Update(int id, OrderCreateUpdateDto dto, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        var (customer, restaurant, items) = await ResolveAndValidateAsync(dto, ct);

        mapper.Map(dto, order);
        order.Customer = customer;
        order.Restaurant = restaurant;
        order.Items = items;

        await orderRepository.SaveChangesAsync(ct);
        return mapper.Map<OrderDto>(order);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Order with Id {id} not found");

        await orderRepository.RemoveAsync(order, ct);
    }

    private async Task<(Customer Customer, Restaurant Restaurant, List<OrderItem> Items)> ResolveAndValidateAsync(
        OrderCreateUpdateDto dto,
        CancellationToken ct)
    {
        if (dto.DeliveredAt.HasValue && dto.DeliveredAt.Value < dto.CreatedAt)
        {
            throw new ArgumentException("Delivery time cannot be earlier than order creation time.");
        }

        var customer = await customerRepository.GetByIdAsync(dto.CustomerId, ct)
            ?? throw new KeyNotFoundException($"Customer with Id {dto.CustomerId} not found");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId, ct)
            ?? throw new KeyNotFoundException($"Restaurant with Id {dto.RestaurantId} not found");

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            var dish = await dishRepository.GetByIdAsync(itemDto.DishId, ct)
                ?? throw new KeyNotFoundException($"Dish with Id {itemDto.DishId} not found");

            if (dish.Restaurant.Id != restaurant.Id)
            {
                throw new ArgumentException($"Dish '{dish.Name}' does not belong to restaurant '{restaurant.Name}'.");
            }

            var orderItem = mapper.Map<OrderItem>(itemDto);
            orderItem.Dish = dish;
            items.Add(orderItem);
        }

        return (customer, restaurant, items);
    }
}
