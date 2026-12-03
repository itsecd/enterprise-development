using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель клиента для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор клиента</param>
/// <param name="Name">Имя и фамилия клиента</param>
/// <param name="Phone">Номер телефона</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
public sealed record CustomerDto(int Id, string Name, string Phone, string DeliveryAddress);

/// <summary>
/// Модель для создания или обновления клиента
/// </summary>
/// <param name="Name">Имя и фамилия клиента</param>
/// <param name="Phone">Номер телефона</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
public sealed record CreateCustomerDto(
    [Required, MaxLength(150)] string Name,
    [Required, Phone] string Phone,
    [Required, MaxLength(250)] string DeliveryAddress);