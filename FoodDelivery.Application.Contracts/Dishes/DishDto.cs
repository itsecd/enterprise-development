using FoodDelivery.Application.Contracts.Categories;

namespace FoodDelivery.Application.Contracts.Dishes;

/// <summary>
/// Выходной DTO блюда.
/// </summary>
public class DishDto : IHasId<int>
{
    /// <summary>
    /// Идентификатор блюда.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название блюда.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Вес блюда в граммах.
    /// </summary>
    public int Weight { get; set; }

    /// <summary>
    /// Цена блюда.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Идентификатор категории блюда.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Категория блюда.
    /// </summary>
    public required CategoryDto Category { get; set; }
}
