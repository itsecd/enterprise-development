using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с ресторанами
/// </summary>
/// <param name="service">Сервис ресторанов</param>
[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantsController(IRestaurantService service)
    : CrudControllerBase<RestaurantDto, CreateRestaurantDto>(service, x => x.Id);