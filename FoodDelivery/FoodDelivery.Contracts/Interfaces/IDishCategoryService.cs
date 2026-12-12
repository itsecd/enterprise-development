using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления категориями блюд
/// </summary>
public interface IDishCategoryService : ICrudService<DishCategoryDto, CreateDishCategoryDto>;