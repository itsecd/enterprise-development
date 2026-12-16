using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using FoodDelivery.Domain.Services;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над заказами
/// </summary>
public class OrderService(
    IOrderRepository orderRepository,
    IRepository<OrderItem, int> orderItemRepository,
    IRepository<Customer, int> customerRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Courier, int> courierRepository,
    IRepository<Dish, int> dishRepository) : IOrderService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<OrderDto> Create(OrderCreateUpdateDto dto)
    {
        var customer = await customerRepository.Read(dto.CustomerId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        if (dto.CourierId.HasValue)
        {
            _ = await courierRepository.Read(dto.CourierId.Value)
                ?? throw new KeyNotFoundException($"Курьер с идентификатором {dto.CourierId.Value} не найден");
        }

        var items = new List<OrderItem>(dto.Items.Count);
        foreach (var itemDto in dto.Items)
        {
            if (itemDto.Quantity <= 0)
            {
                throw new ArgumentException("Количество единиц блюда должно быть положительным");
            }

            if (itemDto.UnitPrice < 0)
            {
                throw new ArgumentException("Цена блюда не может быть отрицательной");
            }

            _ = await dishRepository.Read(itemDto.DishId)
                ?? throw new KeyNotFoundException($"Блюдо с идентификатором {itemDto.DishId} не найдено");

            items.Add(new OrderItem
            {
                DishId = itemDto.DishId,
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice
            });
        }

        var order = new Order
        {
            CustomerId = customer.Id,
            RestaurantId = restaurant.Id,
            CourierId = dto.CourierId,
            CreatedAt = dto.CreatedAt,
            DeliveredAt = dto.DeliveredAt,
            DeliveryAddress = dto.DeliveryAddress,
            Status = dto.Status,
            PaymentMethod = dto.PaymentMethod,
            DeliveryFee = dto.DeliveryFee,
            Items = items
        };

        order.Total = OrderCostCalculator.CalculateTotal(order);

        var created = await orderRepository.Create(order);
        return created.ToDto();
    }

    /// <summary>
    /// Пакетное создание списка заказов
    /// </summary>
    public async Task<IList<OrderDto>> CreateBatch(IList<OrderCreateUpdateDto> dtos)
    {
        if (dtos.Count == 0)
        {
            return [];
        }

        var customerIds = (await customerRepository.ReadAll()).Select(c => c.Id).ToHashSet();
        var restaurantIds = (await restaurantRepository.ReadAll()).Select(r => r.Id).ToHashSet();
        var courierIds = (await courierRepository.ReadAll()).Select(c => c.Id).ToHashSet();
        var dishIds = (await dishRepository.ReadAll()).Select(d => d.Id).ToHashSet();

        var orders = new List<Order>(dtos.Count);
        foreach (var dto in dtos)
        {
            if (!customerIds.Contains(dto.CustomerId))
            {
                throw new KeyNotFoundException($"Клиент с идентификатором {dto.CustomerId} не найден");
            }

            if (!restaurantIds.Contains(dto.RestaurantId))
            {
                throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");
            }

            if (dto.CourierId.HasValue && !courierIds.Contains(dto.CourierId.Value))
            {
                throw new KeyNotFoundException($"Курьер с идентификатором {dto.CourierId.Value} не найден");
            }

            var items = new List<OrderItem>(dto.Items.Count);
            foreach (var itemDto in dto.Items)
            {
                if (itemDto.Quantity <= 0)
                {
                    throw new ArgumentException("Количество единиц блюда должно быть положительным");
                }

                if (itemDto.UnitPrice < 0)
                {
                    throw new ArgumentException("Цена блюда не может быть отрицательной");
                }

                if (!dishIds.Contains(itemDto.DishId))
                {
                    throw new KeyNotFoundException($"Блюдо с идентификатором {itemDto.DishId} не найдено");
                }

                items.Add(new OrderItem
                {
                    DishId = itemDto.DishId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice
                });
            }

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                RestaurantId = dto.RestaurantId,
                CourierId = dto.CourierId,
                CreatedAt = dto.CreatedAt,
                DeliveredAt = dto.DeliveredAt,
                DeliveryAddress = dto.DeliveryAddress,
                Status = dto.Status,
                PaymentMethod = dto.PaymentMethod,
                DeliveryFee = dto.DeliveryFee,
                Items = items
            };

            order.Total = OrderCostCalculator.CalculateTotal(order);
            orders.Add(order);
        }

        var created = await orderRepository.CreateRange(orders);
        return [.. created.Select(order => order.ToDto())];
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<OrderDto?> Get(int dtoId)
    {
        var order = await orderRepository.Read(dtoId);
        return order?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<OrderDto>> GetAll()
    {
        var orders = await orderRepository.ReadAll();
        return [.. orders.Select(order => order.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<OrderDto> Update(OrderCreateUpdateDto dto, int dtoId)
    {
        var existing = await orderRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {dtoId} не найден");

        var customer = await customerRepository.Read(dto.CustomerId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        if (dto.CourierId.HasValue)
        {
            _ = await courierRepository.Read(dto.CourierId.Value)
                ?? throw new KeyNotFoundException($"Курьер с идентификатором {dto.CourierId.Value} не найден");
        }

        existing.CustomerId = customer.Id;
        existing.RestaurantId = restaurant.Id;
        existing.CourierId = dto.CourierId;
        existing.CreatedAt = dto.CreatedAt;
        existing.DeliveredAt = dto.DeliveredAt;
        existing.DeliveryAddress = dto.DeliveryAddress;
        existing.Status = dto.Status;
        existing.PaymentMethod = dto.PaymentMethod;
        existing.DeliveryFee = dto.DeliveryFee;
        existing.Total = OrderCostCalculator.CalculateTotal(existing);

        var updated = await orderRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await orderRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка позиций заказа
    /// </summary>
    public async Task<IList<OrderItemDto>> GetOrderItems(int orderId)
    {
        var items = await orderItemRepository.ReadAll();
        return [.. items.Where(item => item.OrderId == orderId).Select(item => item.ToDto())];
    }
}
