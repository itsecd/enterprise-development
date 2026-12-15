using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Класс ресторана.
/// </summary>
[Table("restaurants", Schema = "food_delivery")]
public class Restaurant
{
    /// <summary>
    /// ID ресторана.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Название ресторана.
    /// </summary>
    [Required]
    [MaxLength(150)]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Адрес ресторана.
    /// </summary>
    [Required]
    [MaxLength(300)]
    [Column("address")]
    public required string Address { get; set; }

    /// <summary>
    /// Рейтинг ресторана.
    /// </summary>
    [Column("rating")]
    public double Rating { get; set; }

    /// <summary>
    /// Часы работы ресторана.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [Column("working_hours")]
    public required string WorkingHours { get; set; }
}
