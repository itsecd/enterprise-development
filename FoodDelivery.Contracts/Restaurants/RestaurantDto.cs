namespace FoodDelivery.Contracts.Restaurants;

/// <summary>
/// Информация о ресторане-партнёре.
/// </summary>
/// <param name="Id">Идентификатор ресторана.</param>
/// <param name="Name">Название ресторана.</param>
/// <param name="Address">Адрес ресторана.</param>
/// <param name="Rating">Рейтинг ресторана.</param>
/// <param name="OpenTime">Время открытия ресторана.</param>
/// <param name="CloseTime">Время закрытия ресторана.</param>
public record RestaurantDto(int Id, string Name, string Address, double Rating, TimeOnly OpenTime, TimeOnly CloseTime);