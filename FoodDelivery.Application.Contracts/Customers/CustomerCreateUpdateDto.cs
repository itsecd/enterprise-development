using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Customers;

/// <summary>
/// DTO для создания или обновления клиента.
/// </summary>
/// <param name="LastName">Фамилия клиента.</param>
/// <param name="FirstName">Имя клиента.</param>
/// <param name="Patronymic">Отчество клиента (при наличии).</param>
/// <param name="PhoneNumber">Контактный номер телефона.</param>
/// <param name="DeliveryAddress">Адрес доставки.</param>
public sealed record CustomerCreateUpdateDto(
    [Required] [StringLength(100)] string LastName,
    [Required] [StringLength(100)] string FirstName,
    [StringLength(100)] string? Patronymic,
    [Required] [Phone] [StringLength(30)] string PhoneNumber,
    [Required] [StringLength(300)] string DeliveryAddress);
