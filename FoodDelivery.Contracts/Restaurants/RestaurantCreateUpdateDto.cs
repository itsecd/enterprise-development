namespace FoodDelivery.Contracts.Restaurants;

/// <summary>
/// Данные для создания или обновления ресторана.
/// </summary>
/// <param name="Name">Название ресторана.</param>
/// <param name="Address">Адрес ресторана.</param>
/// <param name="Rating">Рейтинг ресторана.</param>
/// <param name="OpenTime">Время открытия ресторана.</param>
/// <param name="CloseTime">Время закрытия ресторана.</param>
public record RestaurantCreateUpdateDto(string Name, string Address, double Rating, TimeOnly OpenTime, TimeOnly CloseTime);