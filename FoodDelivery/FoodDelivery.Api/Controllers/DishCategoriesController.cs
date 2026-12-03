using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с категориями блюд
/// </summary>
/// <param name="service">Сервис категорий блюд</param>
[ApiController]
[Route("api/dish-categories")]
public sealed class DishCategoriesController(IDishCategoryService service)
    : CrudControllerBase<DishCategoryDto, CreateDishCategoryDto>(service, x => x.Id);