using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для CRUD-операций над блюдами
/// </summary>
public class DishController(
    IApplicationService<DishDto, DishCreateUpdateDto, int> crudService,
    ILogger<DishController> logger)
    : CrudControllerBase<DishDto, DishCreateUpdateDto, int>(crudService, logger);
