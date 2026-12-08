using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Позиция в заказе.
/// </summary>
[Table("order_items", Schema = "food_delivery")]
public class OrderItem
{
    /// <summary>
    /// ID позиции.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// ID заказа, в котором есть эта позиция.
    /// </summary>
    [Column("order_id")]
    public int OrderId { get; set; }

    /// <summary>
    /// Ссылка на заказ.
    /// </summary>
    [ForeignKey(nameof(OrderId))]
    public virtual Order? Order { get; set; }

    /// <summary>
    /// ID блюда.
    /// </summary>
    [Column("dish_id")]
    public int DishId { get; set; }

    /// <summary>
    /// Ссылка на блюдо.
    /// </summary>
    [ForeignKey(nameof(DishId))]
    public virtual Dish Dish { get; set; } = null!;

    /// <summary>
    /// Количество блюд в позиции.
    /// </summary>
    [Column("quantity")]
    public int Quantity { get; set; }
}
