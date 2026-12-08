using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Класс заказа.
/// </summary>
[Table("orders", Schema = "food_delivery")]
public class Order
{
    /// <summary>
    /// ID заказа.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Время приготовления.
    /// </summary>
    [Column("cooked_at", TypeName = "datetime2")]
    public DateTime CookedAt { get; set; }

    /// <summary>
    /// Время доставки.
    /// </summary>
    [Column("delivered_at", TypeName = "datetime2")]
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// ID клиента.
    /// </summary>
    [Column("client_id")]
    public int ClientId { get; set; }

    /// <summary>
    /// Ссылка на клиента.
    /// </summary>
    [ForeignKey(nameof(ClientId))]
    public virtual Client Client { get; set; } = null!;

    /// <summary>
    /// ID ресторана.
    /// </summary>
    [Column("restaurant_id")]
    public int RestaurantId { get; set; }

    /// <summary>
    /// Ссылка на ресторан.
    /// </summary>
    [ForeignKey(nameof(RestaurantId))]
    public virtual Restaurant Restaurant { get; set; } = null!;

    /// <summary>
    /// Список заказанных позиций.
    /// </summary>
    public virtual List<OrderItem> Items { get; set; } = [];

    /// <summary>
    /// Общая сумма заказа.
    /// </summary>
    [NotMapped]
    public decimal TotalAmount => Items.Sum(item => item.Dish.Price * item.Quantity);
}
