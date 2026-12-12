using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель ресторана для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор ресторана</param>
/// <param name="Name">Название ресторана</param>
/// <param name="Address">Адрес ресторана</param>
/// <param name="Rating">Рейтинг ресторана</param>
/// <param name="WorkingHours">Время работы ресторана</param>
/// <param name="IsActive">Активный статус ресторана</param>
public sealed record RestaurantDto(int Id, string Name, string Address, double Rating, string WorkingHours, bool IsActive);

/// <summary>
/// Модель для создания или обновления ресторана
/// </summary>
/// <param name="Name">Название ресторана</param>
/// <param name="Address">Адрес ресторана</param>
/// <param name="Rating">Рейтинг ресторана</param>
/// <param name="WorkingHours">Время работы ресторана</param>
/// <param name="IsActive">Активный статус ресторана</param>
public sealed record CreateRestaurantDto(
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(250)] string Address,
    [Range(0, 5)] double Rating,
    [Required, MaxLength(50)] string WorkingHours,
    bool IsActive);