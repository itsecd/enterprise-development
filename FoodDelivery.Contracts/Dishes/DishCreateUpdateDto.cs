namespace FoodDelivery.Contracts.Dishes;

/// <summary>
/// Данные для создания или обновления блюда.
/// </summary>
/// <param name="Name">Название блюда.</param>
/// <param name="Weight">Вес порции в граммах.</param>
/// <param name="Price">Цена блюда.</param>
/// <param name="CategoryId">Идентификатор категории блюда.</param>
/// <param name="RestaurantId">Идентификатор ресторана, к которому относится блюдо.</param>
public record DishCreateUpdateDto(string Name, int Weight, decimal Price, int CategoryId, int RestaurantId);