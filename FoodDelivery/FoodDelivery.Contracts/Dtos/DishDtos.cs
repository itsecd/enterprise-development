using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель блюда для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор блюда</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="Name">Название блюда</param>
/// <param name="Weight">Вес порции</param>
/// <param name="Price">Стоимость блюда</param>
/// <param name="CategoryId">Идентификатор категории блюда</param>
public sealed record DishDto(int Id, int RestaurantId, string Name, int Weight, decimal Price, int CategoryId);

/// <summary>
/// Модель для создания или обновления блюда
/// </summary>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="Name">Название блюда</param>
/// <param name="Weight">Вес порции</param>
/// <param name="Price">Стоимость блюда</param>
/// <param name="CategoryId">Идентификатор категории блюда</param>
public sealed record CreateDishDto(
    [Range(1, int.MaxValue)] int RestaurantId,
    [Required, MaxLength(150)] string Name,
    [Range(1, 10000)] int Weight,
    [Range(0.01, 1000000)] decimal Price,
    [Range(1, int.MaxValue)] int CategoryId);