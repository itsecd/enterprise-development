namespace FoodDelivery.Application.Contracts.Dishes;

/// <summary>
/// Контракт сервиса управления блюдами.
/// </summary>
public interface IDishService : IApplicationService<DishDto, DishCreateUpdateDto, int>
{
}
