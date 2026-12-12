using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с блюдами из меню ресторанов
/// </summary>
/// <param name="service">Сервис блюд</param>
[ApiController]
[Route("api/dishes")]
public sealed class DishesController(IDishService service)
    : CrudControllerBase<DishDto, CreateDishDto>(service, x => x.Id);