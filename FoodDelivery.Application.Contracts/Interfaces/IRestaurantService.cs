using FoodDelivery.Application.Contracts.Dto;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для работы с ресторанами
/// </summary>
public interface IRestaurantService : IApplicationService<RestaurantDto, RestaurantCreateUpdateDto, int>
{
    /// <summary>
    /// Получить меню (список блюд) указанного ресторана
    /// </summary>
    public Task<IList<DishDto>> GetDishes(int restaurantId);

    /// <summary>
    /// Получить список заказов, оформленных в указанном ресторане
    /// </summary>
    public Task<IList<OrderDto>> GetOrders(int restaurantId);
}
