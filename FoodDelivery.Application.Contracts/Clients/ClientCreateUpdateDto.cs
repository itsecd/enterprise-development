using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Clients;

/// <summary>
/// Входной DTO для создания и обновления клиента службы доставки.
/// </summary>
public class ClientCreateUpdateDto
{
    /// <summary>
    /// ФИО клиента.
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public required string FullName { get; set; }

    /// <summary>
    /// Контактный телефон клиента.
    /// </summary>
    [Required]
    [Phone]
    [StringLength(30, MinimumLength = 5)]
    public required string Phone { get; set; }

    /// <summary>
    /// Адрес доставки клиента.
    /// </summary>
    [Required]
    [StringLength(300, MinimumLength = 1)]
    public required string DeliveryAddress { get; set; }
}
