namespace FoodDelivery.Application.Contracts.Restaurants;

/// <summary>
/// Контракт сервиса управления ресторанами.
/// </summary>
public interface IRestaurantService : IApplicationService<RestaurantDto, RestaurantCreateUpdateDto, int>
{
}
