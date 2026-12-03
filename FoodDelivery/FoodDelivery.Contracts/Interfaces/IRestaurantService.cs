using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления ресторанами
/// </summary>
public interface IRestaurantService : ICrudService<RestaurantDto, CreateRestaurantDto>;