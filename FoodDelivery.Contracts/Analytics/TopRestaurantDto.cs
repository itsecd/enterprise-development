namespace FoodDelivery.Contracts.Analytics;

/// <summary>
/// DTO ресторана с количеством оформленных в нём заказов.
/// </summary>
/// <param name="RestaurantId">Идентификатор ресторана.</param>
/// <param name="Name">Название ресторана.</param>
/// <param name="OrderCount">Количество оформленных заказов.</param>
public record TopRestaurantDto(int RestaurantId, string Name, int OrderCount);