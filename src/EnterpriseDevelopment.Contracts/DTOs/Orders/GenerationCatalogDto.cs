using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;

namespace EnterpriseDevelopment.Contracts.DTOs.Orders;

/// <summary>
/// Снимок каталога для генерации заказов
/// </summary>
/// <param name="Clients">Доступные клиенты</param>
/// <param name="Restaurants">Доступные рестораны</param>
/// <param name="Dishes">Доступные блюда</param>
public record GenerationCatalogDto(
    List<ClientDto> Clients,
    List<RestaurantDto> Restaurants,
    List<DishDto> Dishes);
