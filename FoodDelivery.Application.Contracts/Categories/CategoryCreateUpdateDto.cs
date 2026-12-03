using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Categories;

/// <summary>
/// Входной DTO для создания и обновления категории блюда.
/// </summary>
public class CategoryCreateUpdateDto
{
    /// <summary>
    /// Название категории.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; set; }
}
