namespace FoodDelivery.Contracts;

/// <summary>
/// Данные блюда.
/// </summary>
/// <param name="Name">Название.</param>
/// <param name="Weight">Вес блюда.</param>
/// <param name="Price">Цена блюда.</param>
/// <param name="CategoryId">Идентификатор категории блюд.</param>
/// <param name="RestaurantId">Идентификатор ресторана.</param>
public record DishCreateUpdateDto(
    string Name,
    int Weight,
    decimal Price,
    int CategoryId,
    int RestaurantId);
