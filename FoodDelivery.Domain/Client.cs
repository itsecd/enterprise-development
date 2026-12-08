using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDelivery.Domain;

/// <summary>
/// Класс клиента.
/// </summary>
[Table("clients", Schema = "food_delivery")]
public class Client
{
    /// <summary>
    /// ID клиента.
    /// </summary>
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// ФИО клиента.
    /// </summary>
    [Required]
    [MaxLength(200)]
    [Column("full_name")]
    public required string FullName { get; set; }

    /// <summary>
    /// Телефон клиента.
    /// </summary>
    [Required]
    [MaxLength(30)]
    [Column("phone")]
    public required string Phone { get; set; }

    /// <summary>
    /// Адрес доставки.
    /// </summary>
    [Required]
    [MaxLength(300)]
    [Column("delivery_address")]
    public required string DeliveryAddress { get; set; }
}
