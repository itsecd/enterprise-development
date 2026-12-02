namespace FoodDelivery.Contracts;

/// <summary>Данные клиента.</summary>
public record ClientDto(int Id, string FullName, string PhoneNumber, string DeliveryAddress);
/// <summary>Данные ресторана.</summary>
public record RestaurantDto(int Id, string Name, string Address, double Rating, TimeOnly OpeningTime, TimeOnly ClosingTime);
/// <summary>Данные категории блюд.</summary>
public record CategoryDto(int Id, string Name);
/// <summary>Данные блюда.</summary>
public record DishDto(int Id, string Name, int Weight, decimal Price, int CategoryId, int RestaurantId);
/// <summary>Данные заказа.</summary>
public record OrderDto(int Id, int ClientId, int RestaurantId, DateTimeOffset CreatedAt, DateTimeOffset DeliveredAt, decimal TotalAmount)
{
    /// <summary>Время доставки.</summary>
    public TimeSpan DeliveryTime => DeliveredAt - CreatedAt;
}
/// <summary>Данные позиции заказа.</summary>
public record OrderItemDto(int Id, int OrderId, int DishId, int Quantity, decimal UnitPrice)
{
    /// <summary>Стоимость позиции.</summary>
    public decimal TotalPrice => UnitPrice * Quantity;
}
/// <summary>Количество заказов ресторана.</summary>
public record RestaurantOrderCountDto(int RestaurantId, int OrderCount);
/// <summary>Статистика заказов по категории.</summary>
public record CategoryStatisticsDto(int CategoryId, string CategoryName, int OrderCount, decimal AverageOrderAmount, decimal TotalOrderAmount);
/// <summary>Расходы клиента.</summary>
public record ClientSpendingDto(int ClientId, decimal TotalSpent);
