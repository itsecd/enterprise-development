using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления блюдами
/// </summary>
public interface IDishService : ICrudService<DishDto, CreateDishDto>;