using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Mapping;

/// <summary>
/// Методы расширения для преобразования доменных моделей в DTO
/// </summary>
public static class DtoMapper
{
    /// <summary>
    /// Преобразовать категорию блюд в DTO
    /// </summary>
    public static DishCategoryDto ToDto(this DishCategory entity)
    {
        return new DishCategoryDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    /// <summary>
    /// Преобразовать ресторан в DTO
    /// </summary>
    public static RestaurantDto ToDto(this Restaurant entity)
    {
        return new RestaurantDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            Rating = entity.Rating,
            WorkingHours = entity.WorkingHours
        };
    }

    /// <summary>
    /// Преобразовать блюдо в DTO
    /// </summary>
    public static DishDto ToDto(this Dish entity)
    {
        return new DishDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Weight = entity.Weight,
            Price = entity.Price,
            CategoryId = entity.CategoryId,
            RestaurantId = entity.RestaurantId
        };
    }

    /// <summary>
    /// Преобразовать клиента в DTO
    /// </summary>
    public static CustomerDto ToDto(this Customer entity)
    {
        return new CustomerDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            PhoneNumber = entity.PhoneNumber,
            Address = entity.Address
        };
    }

    /// <summary>
    /// Преобразовать курьера в DTO
    /// </summary>
    public static CourierDto ToDto(this Courier entity)
    {
        return new CourierDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            PhoneNumber = entity.PhoneNumber,
            Transport = entity.Transport
        };
    }

    /// <summary>
    /// Преобразовать позицию заказа в DTO
    /// </summary>
    public static OrderItemDto ToDto(this OrderItem entity)
    {
        return new OrderItemDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            DishId = entity.DishId,
            Quantity = entity.Quantity,
            UnitPrice = entity.UnitPrice
        };
    }

    /// <summary>
    /// Преобразовать заказ в DTO
    /// </summary>
    public static OrderDto ToDto(this Order entity)
    {
        return new OrderDto
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            RestaurantId = entity.RestaurantId,
            CourierId = entity.CourierId,
            CreatedAt = entity.CreatedAt,
            DeliveredAt = entity.DeliveredAt,
            DeliveryDuration = entity.DeliveryDuration,
            DeliveryAddress = entity.DeliveryAddress,
            Status = entity.Status,
            PaymentMethod = entity.PaymentMethod,
            DeliveryFee = entity.DeliveryFee,
            Total = entity.Total,
            Items = [.. entity.Items.Select(item => item.ToDto())]
        };
    }
}
