namespace FoodDelivery.Contracts;

/// <summary>
/// Количество заказов ресторана.
/// </summary>
/// <param name="RestaurantId">Идентификатор ресторана.</param>
/// <param name="OrderCount">Количество заказов.</param>
public record RestaurantOrderCountDto(int RestaurantId, int OrderCount);
