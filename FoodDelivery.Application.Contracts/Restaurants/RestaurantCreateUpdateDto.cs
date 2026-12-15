using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Restaurants;

/// <summary>
/// Входной DTO для создания и обновления ресторана-партнёра.
/// </summary>
public class RestaurantCreateUpdateDto
{
    /// <summary>
    /// Название ресторана.
    /// </summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public required string Name { get; set; }

    /// <summary>
    /// Адрес ресторана.
    /// </summary>
    [Required]
    [StringLength(300, MinimumLength = 1)]
    public required string Address { get; set; }

    /// <summary>
    /// Рейтинг ресторана (от 0 до 5).
    /// </summary>
    [Range(0.0, 5.0)]
    public double Rating { get; set; }

    /// <summary>
    /// Часы работы ресторана.
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string WorkingHours { get; set; }
}
