using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Dishes;

/// <summary>
/// Входной DTO для создания и обновления блюда.
/// </summary>
public class DishCreateUpdateDto
{
    /// <summary>
    /// Название блюда.
    /// </summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public required string Title { get; set; }

    /// <summary>
    /// Вес блюда в граммах.
    /// </summary>
    [Range(1, 50000)]
    public int Weight { get; set; }

    /// <summary>
    /// Цена блюда.
    /// </summary>
    [Range(0.01, 1000000.0)]
    public decimal Price { get; set; }

    /// <summary>
    /// Идентификатор категории блюда.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
