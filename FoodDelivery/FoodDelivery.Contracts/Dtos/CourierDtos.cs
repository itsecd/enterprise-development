using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель курьера для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор курьера</param>
/// <param name="FullName">Полное имя курьера</param>
/// <param name="Phone">Номер телефона</param>
/// <param name="Vehicle">Транспорт курьера</param>
/// <param name="IsActive">Активный статус курьера</param>
public sealed record CourierDto(int Id, string FullName, string Phone, string Vehicle, bool IsActive);

/// <summary>
/// Модель для создания или обновления курьера
/// </summary>
/// <param name="FullName">Полное имя курьера</param>
/// <param name="Phone">Номер телефона</param>
/// <param name="Vehicle">Транспортное средство курьера</param>
/// <param name="IsActive">Активный статус курьера</param>
public sealed record CreateCourierDto(
    [Required, MaxLength(150)] string FullName,
    [Required, Phone] string Phone,
    [Required, MaxLength(100)] string Vehicle,
    bool IsActive);