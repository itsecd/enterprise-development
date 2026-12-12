using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель категории блюд для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор категории</param>
/// <param name="Name">Название категории блюд</param>
public sealed record DishCategoryDto(int Id, string Name);

/// <summary>
/// Модель для создания или обновления категории блюд
/// </summary>
/// <param name="Name">Название категории блюд</param>
public sealed record CreateDishCategoryDto([Required, MaxLength(100)] string Name);