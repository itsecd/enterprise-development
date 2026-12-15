using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Заказанное блюдо.
/// </summary>
[Table("dishes", Schema = "food_delivery")]
public class Dish
{
    /// <summary>
    /// ID блюда.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Название блюда.
    /// </summary>
    [Required]
    [MaxLength(150)]
    [Column("title")]
    public required string Title { get; set; }

    /// <summary>
    /// Вес в граммах.
    /// </summary>
    [Column("weight")]
    public int Weight { get; set; }

    /// <summary>
    /// Цена блюда.
    /// </summary>
    [Column("price", TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    /// <summary>
    /// ID категории блюда.
    /// </summary>
    [Column("category_id")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Ссылка на категорию блюда.
    /// </summary>
    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; } = null!;
}
