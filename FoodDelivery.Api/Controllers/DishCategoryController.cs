using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для CRUD-операций над категориями блюд
/// </summary>
public class DishCategoryController(
    IDishCategoryService crudService,
    ILogger<DishCategoryController> logger)
    : CrudControllerBase<DishCategoryDto, DishCategoryCreateUpdateDto, int>(crudService, logger)
{
    /// <summary>
    /// Получение списка блюд указанной категории
    /// </summary>
    [HttpGet("{id}/dishes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<DishDto>>> GetDishes(int id)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Id} parameter", nameof(GetDishes), GetType().Name, id);
        try
        {
            var res = await crudService.GetDishes(id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetDishes), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetDishes), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }
}
