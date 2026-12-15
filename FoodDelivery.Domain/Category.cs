using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Категория блюда.
/// </summary>
[Table("categories", Schema = "food_delivery")]
public class Category
{
    /// <summary>
    /// ID категории.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Название категории.
    /// </summary>
    [Required]
    [MaxLength(100)]
    [Column("name")]
    public required string Name { get; set; }
}
