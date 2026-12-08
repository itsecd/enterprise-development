namespace FoodDelivery.Contracts.Dishes;

/// <summary>
/// Информация о блюде из меню ресторана.
/// </summary>
/// <param name="Id">Идентификатор блюда.</param>
/// <param name="Name">Название блюда.</param>
/// <param name="Weight">Вес порции в граммах.</param>
/// <param name="Price">Цена блюда.</param>
/// <param name="CategoryId">Идентификатор категории блюда.</param>
/// <param name="RestaurantId">Идентификатор ресторана, к которому относится блюдо.</param>
public record DishDto(int Id, string Name, int Weight, decimal Price, int CategoryId, int RestaurantId);